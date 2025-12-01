using UnityEngine;
using System.Threading.Tasks;
using System.Collections;
using System.Collections.Generic;
using System;
using LawnCareSimulator.Simulation;
using LawnCareSimulator.Rendering;

namespace LawnCareSimulator.Core
{
    /// <summary>
    /// Handles "Hybrid Time-Lapse" logic.
    /// For long durations, runs the simulation in a background thread,
    /// captures keyframes, and plays them back visually.
    /// </summary>
    [RequireComponent(typeof(TimeSystem))]
    public class TimeLapseController : MonoBehaviour
    {
        private TimeSystem timeSystem;
        private GameManager gameManager;
        
        private bool isSimulating = false;
        private List<SimulationKeyframe> keyframes;

        [Header("Playback Settings")]
        [SerializeField] private float playbackDurationSeconds = 3.0f; // Target duration for the visual timelapse

        // Structs to hold lightweight visual data
        private struct CellVisualData
        {
            public float heightMm;
            public float healthPercent;
            public float densityPercent;
            public float weedDensity;
            public float weedBiomass;

            public CellVisualData(GrassCellState cell)
            {
                heightMm = cell.heightMm;
                healthPercent = cell.healthPercent;
                densityPercent = cell.densityPercent;
                if (cell.weedState != null)
                {
                    weedDensity = cell.weedState.crabgrassDensity;
                    weedBiomass = cell.weedState.weedBiomass;
                }
                else
                {
                    weedDensity = 0f;
                    weedBiomass = 0f;
                }
            }
        }

        private struct SimulationKeyframe
        {
            public int tick;
            public CellVisualData[] cells;

            public SimulationKeyframe(int t, GrassCellState[,] grid)
            {
                tick = t;
                int width = grid.GetLength(0);
                int height = grid.GetLength(1);
                cells = new CellVisualData[width * height];

                for (int x = 0; x < width; x++)
                {
                    for (int y = 0; y < height; y++)
                    {
                        cells[y * width + x] = new CellVisualData(grid[x, y]);
                    }
                }
            }
        }

        private void Start()
        {
            timeSystem = GetComponent<TimeSystem>();
            gameManager = GameManager.Instance;
        }

        public async void StartBackgroundTimeLapse(int days)
        {
            if (isSimulating) return;
            
            // Lazy initialization if Start hasn't run or references missing
            if (timeSystem == null) timeSystem = GetComponent<TimeSystem>();
            if (gameManager == null) gameManager = GameManager.Instance;
            
            if (timeSystem == null || gameManager == null)
            {
                Debug.LogError("TimeLapseController: Missing references!");
                return;
            }

            Debug.Log($"Starting Background Time-Lapse for {days} days...");
            isSimulating = true;
            
            // 1. Pause normal game loop
            timeSystem.Pause();
            
            // 2. Setup Simulation
            int startTick = timeSystem.CurrentTick;
            int ticksToSimulate = days * timeSystem.TicksPerDay;
            
            // Get system references (must be accessed on main thread)
            var weather = gameManager.Weather;
            var soil = gameManager.SoilGrid;
            var plants = gameManager.PlantGrowth;
            var weeds = gameManager.WeedSystem;
            var lawnGrid = gameManager.LawnGrid;

            // Initialize keyframes list
            keyframes = new List<SimulationKeyframe>();
            
            // Capture initial state (Keyframe 0)
            keyframes.Add(new SimulationKeyframe(startTick, lawnGrid.GetAllCells()));

            // 3. Run Simulation in Background Task
            await Task.Run(() =>
            {
                for (int i = 0; i < ticksToSimulate; i++)
                {
                    int currentTick = startTick + i + 1;
                    
                    // Execute Simulation Loop
                    if (weather != null) weather.UpdateTick(currentTick);
                    if (soil != null) soil.UpdateTick(currentTick);
                    if (plants != null) plants.UpdateTick(currentTick); // Multithreaded internally
                    
                    // Daily updates
                    if (currentTick % 96 == 0)
                    {
                         if (weather != null) weather.GenerateNextDayWeather();
                         if (weeds != null) weeds.UpdateDaily();
                         
                         // Capture Keyframe (Every Day)
                         keyframes.Add(new SimulationKeyframe(currentTick, lawnGrid.GetAllCells()));
                    }
                }
                // Capture final state
                keyframes.Add(new SimulationKeyframe(startTick + ticksToSimulate, lawnGrid.GetAllCells()));
            });

            // 4. Sync Date immediately (game logic is done)
            Debug.Log($"Background Simulation Complete. Captured {keyframes.Count} keyframes. Playing visual...");
            
            // Sync time system to target date
            GameDate currentDate = timeSystem.CurrentDate;
            DateTime currentDt = new DateTime(currentDate.Year, currentDate.Month, currentDate.Day, currentDate.Hour, currentDate.Minute, 0);
            DateTime targetDt = currentDt.AddDays(days);
            GameDate targetGameDate = new GameDate(targetDt.Year, targetDt.Month, targetDt.Day, targetDt.Hour, targetDt.Minute);
            timeSystem.SkipToDate(targetGameDate);

            // 5. Start Visual Playback
            StartCoroutine(PlaybackRoutine(lawnGrid));
        }

        private IEnumerator PlaybackRoutine(LawnGrid lawnGrid)
        {
            var grassRenderer = FindObjectOfType<GrassRenderer>();
            var weedRenderer = FindObjectOfType<WeedRenderer>();
            GrassCellState[,] gridCells = lawnGrid.GetAllCells();
            int width = gridCells.GetLength(0);
            int height = gridCells.GetLength(1);

            float elapsed = 0f;
            
            // Ensure we have valid duration
            float duration = Mathf.Max(0.1f, playbackDurationSeconds);

            while (elapsed < duration)
            {
                elapsed += UnityEngine.Time.unscaledDeltaTime; // Use unscaled time so it runs even if timeScale is 0
                float t = Mathf.Clamp01(elapsed / duration);
                
                // Map t (0-1) to simulation progress (tick)
                float totalTicks = keyframes[keyframes.Count - 1].tick - keyframes[0].tick;
                float currentSimTick = keyframes[0].tick + (totalTicks * t);

                // Find surrounding keyframes
                int k1_idx = 0;
                for (int i = 0; i < keyframes.Count - 1; i++)
                {
                    if (keyframes[i].tick <= currentSimTick && keyframes[i+1].tick >= currentSimTick)
                    {
                        k1_idx = i;
                        break;
                    }
                }

                SimulationKeyframe k1 = keyframes[k1_idx];
                SimulationKeyframe k2 = keyframes[Mathf.Min(k1_idx + 1, keyframes.Count - 1)];

                // Interpolation factor between keyframes
                float segmentT = 0f;
                if (k2.tick > k1.tick)
                {
                    segmentT = (currentSimTick - k1.tick) / (float)(k2.tick - k1.tick);
                }

                // Interpolate and update visuals
                for (int x = 0; x < width; x++)
                {
                    for (int y = 0; y < height; y++)
                    {
                        int index = y * width + x;
                        CellVisualData d1 = k1.cells[index];
                        CellVisualData d2 = k2.cells[index];
                        GrassCellState cell = gridCells[x, y];

                        // Lerp visual properties
                        cell.heightMm = Mathf.Lerp(d1.heightMm, d2.heightMm, segmentT);
                        cell.healthPercent = Mathf.Lerp(d1.healthPercent, d2.healthPercent, segmentT);
                        cell.densityPercent = Mathf.Lerp(d1.densityPercent, d2.densityPercent, segmentT);
                        
                        // Update weed state for visualization
                        if (cell.weedState != null)
                        {
                            cell.weedState.crabgrassDensity = Mathf.Lerp(d1.weedDensity, d2.weedDensity, segmentT);
                            cell.weedState.weedBiomass = Mathf.Lerp(d1.weedBiomass, d2.weedBiomass, segmentT);
                        }
                    }
                }

                // Force Render Updates
                if (grassRenderer != null) grassRenderer.UpdateVisuals();
                // WeedRenderer updates in LateUpdate automatically if enabled

                yield return null;
            }

            // Finalize
            // Ensure grid matches final actual state exactly
            SimulationKeyframe finalKey = keyframes[keyframes.Count - 1];
            for (int x = 0; x < width; x++)
            {
                for (int y = 0; y < height; y++)
                {
                    int index = y * width + x;
                    CellVisualData finalData = finalKey.cells[index];
                    GrassCellState cell = gridCells[x, y];
                    
                    cell.heightMm = finalData.heightMm;
                    cell.healthPercent = finalData.healthPercent;
                    cell.densityPercent = finalData.densityPercent;
                    if (cell.weedState != null) 
                    {
                        cell.weedState.crabgrassDensity = finalData.weedDensity;
                        cell.weedState.weedBiomass = finalData.weedBiomass;
                    }
                }
            }
            
            if (grassRenderer != null) grassRenderer.UpdateVisuals();

            Debug.Log("Visual Playback Complete.");
            isSimulating = false;
            timeSystem.Resume();
        }
    }
}
