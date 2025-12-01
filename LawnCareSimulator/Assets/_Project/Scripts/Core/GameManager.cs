using UnityEngine;
using LawnCareSimulator.Simulation;
using LawnCareSimulator.Rendering;

namespace LawnCareSimulator.Core
{
    /// <summary>
    /// Main game manager - Singleton that coordinates all game systems.
    /// Handles initialization, update order, and system references.
    /// </summary>
    public class GameManager : MonoBehaviour
    {
        // Singleton instance
        private static GameManager _instance;
        public static GameManager Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = FindObjectOfType<GameManager>();
                    if (_instance == null)
                    {
                        Debug.LogError("GameManager not found in scene!");
                    }
                }
                return _instance;
            }
        }

        [Header("Core Systems")]
        [SerializeField] private TimeSystem timeSystem;
        [SerializeField] private SaveManager saveManager;

        [Header("Simulation Systems")]
        [SerializeField] private LawnGrid lawnGrid;
        [SerializeField] private SoilGrid soilGrid;
        [SerializeField] private PlantGrowthSystem plantGrowthSystem;
        [SerializeField] private WeatherSystem weatherSystem;
        [SerializeField] private LightingSystem lightingSystem;
        [SerializeField] private WeedSystem weedSystem;

        [Header("Rendering")]
        [SerializeField] private GrassRenderer grassRenderer;

        [Header("Game State")]
        [SerializeField] private GameState currentState = GameState.MainMenu;
        [SerializeField] private bool isInitialized = false;

        // Public properties
        public TimeSystem Time => timeSystem;
        public LawnGrid LawnGrid => lawnGrid;
        public SoilGrid SoilGrid => soilGrid;
        public WeatherSystem Weather => weatherSystem;
        public PlantGrowthSystem PlantGrowth => plantGrowthSystem;
        public WeedSystem WeedSystem => weedSystem;
        public GameState CurrentState => currentState;

        private void Awake()
        {
            // Singleton pattern
            if (_instance != null && _instance != this)
            {
                Destroy(gameObject);
                return;
            }

            _instance = this;
            DontDestroyOnLoad(gameObject);

            // Validate references
            ValidateReferences();
        }

        private void Start()
        {
            InitializeGame();
        }

        /// <summary>
        /// Initialize all game systems
        /// </summary>
        private void InitializeGame()
        {
            if (isInitialized) return;

            Debug.Log("=== Game Manager Initialization ===");

            // Initialize grids
            if (lawnGrid != null)
            {
                lawnGrid.Initialize();
                Debug.Log("✓ Lawn Grid initialized");
            }

            if (soilGrid != null)
            {
                soilGrid.Initialize();
                Debug.Log("✓ Soil Grid initialized");
            }

            // Initialize weather
            if (weatherSystem != null)
            {
                weatherSystem.Initialize();
                Debug.Log("✓ Weather System initialized");
            }

            // Initialize lighting
            if (lightingSystem != null)
            {
                lightingSystem.Initialize();
                Debug.Log("✓ Lighting System initialized");
            }

            // Initialize renderer (depends on lawn grid)
            if (grassRenderer != null)
            {
                grassRenderer.Initialize();
                Debug.Log("✓ Grass Renderer initialized");
            }

            // Subscribe to time events
            if (timeSystem != null)
            {
                timeSystem.OnTick.AddListener(OnSimulationTick);
                timeSystem.OnDayPassed.AddListener(OnDayPassed);
                Debug.Log("✓ Time System subscribed");
            }

            isInitialized = true;
            Debug.Log("=== Initialization Complete ===");

            // Transition to gameplay
            SetGameState(GameState.Gameplay);
        }

        /// <summary>
        /// Called each simulation tick
        /// </summary>
        private void OnSimulationTick(int tick)
        {
            // Update simulation systems in order

            // 1. Update weather (affects everything else)
            if (weatherSystem != null)
            {
                weatherSystem.UpdateTick(tick);
            }

            // 2. Update lighting (sun position, shadows)
            if (lightingSystem != null && tick % 4 == 0)  // Update every hour
            {
                lightingSystem.UpdateSunPosition(timeSystem.CurrentDate, timeSystem.GetTimeOfDayHours());
            }

            // 3. Update soil (moisture, temperature, nutrients)
            if (soilGrid != null)
            {
                soilGrid.UpdateTick(tick);
            }

            // 4. Update plant growth
            if (plantGrowthSystem != null)
            {
                plantGrowthSystem.UpdateTick(tick);
            }

            // 5. Update weeds (once per day)
            if (weedSystem != null && tick % timeSystem.TicksPerDay == 0)
            {
                weedSystem.UpdateDaily();
            }

            // 6. Update rendering (only if not time-lapsing at high speed)
            if (grassRenderer != null && !timeSystem.IsTimeLapseActive)
            {
                grassRenderer.UpdateVisuals();
            }
        }

        /// <summary>
        /// Called when a day passes
        /// </summary>
        private void OnDayPassed(int dayOfYear)
        {
            Debug.Log($"Day {dayOfYear} complete - Date: {timeSystem.CurrentDate.ToLongString()}");

            // Daily maintenance tasks
            if (weatherSystem != null)
            {
                weatherSystem.GenerateNextDayWeather();
            }

            // Auto-save every 7 days
            if (dayOfYear % 7 == 0 && saveManager != null)
            {
                saveManager.AutoSave();
            }
        }

        /// <summary>
        /// Set game state
        /// </summary>
        public void SetGameState(GameState newState)
        {
            if (currentState == newState) return;

            Debug.Log($"Game State: {currentState} → {newState}");

            // Exit current state
            OnExitState(currentState);

            // Change state
            currentState = newState;

            // Enter new state
            OnEnterState(newState);
        }

        /// <summary>
        /// Handle entering a new state
        /// </summary>
        private void OnEnterState(GameState state)
        {
            switch (state)
            {
                case GameState.MainMenu:
                    timeSystem?.Pause();
                    break;

                case GameState.Gameplay:
                    timeSystem?.Resume();
                    break;

                case GameState.Paused:
                    timeSystem?.Pause();
                    break;

                case GameState.TimeLapse:
                    // Time system handles its own speed during time-lapse
                    break;
            }
        }

        /// <summary>
        /// Handle exiting a state
        /// </summary>
        private void OnExitState(GameState state)
        {
            // Cleanup if needed
        }

        /// <summary>
        /// Start a new game
        /// </summary>
        public void NewGame()
        {
            Debug.Log("Starting new game...");

            // Reset all systems
            lawnGrid?.Initialize();
            soilGrid?.Initialize();
            weatherSystem?.Initialize();

            // Start time
            timeSystem?.Resume();

            SetGameState(GameState.Gameplay);
        }

        /// <summary>
        /// Load a saved game
        /// </summary>
        public void LoadGame(string saveName)
        {
            if (saveManager != null)
            {
                saveManager.LoadGame(saveName);
                SetGameState(GameState.Gameplay);
            }
        }

        /// <summary>
        /// Save current game
        /// </summary>
        public void SaveGame(string saveName)
        {
            if (saveManager != null)
            {
                saveManager.SaveGame(saveName);
            }
        }

        /// <summary>
        /// Pause game
        /// </summary>
        public void PauseGame()
        {
            SetGameState(GameState.Paused);
        }

        /// <summary>
        /// Resume game
        /// </summary>
        public void ResumeGame()
        {
            SetGameState(GameState.Gameplay);
        }

        /// <summary>
        /// Quit to main menu
        /// </summary>
        public void QuitToMenu()
        {
            SetGameState(GameState.MainMenu);
            // Optionally unload gameplay scene
        }

        /// <summary>
        /// Validate all required references are set
        /// </summary>
        private void ValidateReferences()
        {
            bool valid = true;

            if (timeSystem == null)
            {
                Debug.LogError("GameManager: TimeSystem reference missing!");
                valid = false;
            }

            if (lawnGrid == null)
            {
                Debug.LogWarning("GameManager: LawnGrid reference missing!");
            }

            if (soilGrid == null)
            {
                Debug.LogWarning("GameManager: SoilGrid reference missing!");
            }

            if (plantGrowthSystem == null)
            {
                Debug.LogWarning("GameManager: PlantGrowthSystem reference missing!");
            }

            if (weatherSystem == null)
            {
                Debug.LogWarning("GameManager: WeatherSystem reference missing!");
            }

            if (!valid)
            {
                Debug.LogError("GameManager has missing critical references!");
            }
        }

        /// <summary>
        /// Get system statistics for debugging
        /// </summary>
        public string GetSystemStats()
        {
            int grassCellCount = lawnGrid != null ? lawnGrid.GetTotalCells() : 0;
            int activePlants = lawnGrid != null ? lawnGrid.GetAliveCellCount() : 0;

            return $"Grass Cells: {grassCellCount} | Active: {activePlants} | " +
                   $"FPS: {(int)(1f / UnityEngine.Time.deltaTime)} | " +
                   $"{timeSystem?.GetDebugInfo()}";
        }

        private void OnDestroy()
        {
            // Unsubscribe from events
            if (timeSystem != null)
            {
                timeSystem.OnTick.RemoveListener(OnSimulationTick);
                timeSystem.OnDayPassed.RemoveListener(OnDayPassed);
            }
        }

        // Editor helper
        private void OnValidate()
        {
            // Auto-find references if missing
            if (timeSystem == null)
                timeSystem = GetComponentInChildren<TimeSystem>();

            if (lawnGrid == null)
                lawnGrid = FindObjectOfType<LawnGrid>();

            if (soilGrid == null)
                soilGrid = FindObjectOfType<SoilGrid>();
        }
    }

    /// <summary>
    /// Game state enum
    /// </summary>
    public enum GameState
    {
        MainMenu,
        Gameplay,
        Paused,
        TimeLapse,
        Loading
    }
}
