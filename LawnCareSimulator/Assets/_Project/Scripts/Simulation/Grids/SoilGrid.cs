using UnityEngine;

namespace LawnCareSimulator.Simulation
{
    /// <summary>
    /// Manages the 2D grid of soil cells.
    /// Handles moisture distribution, nutrients, temperature.
    /// </summary>
    public class SoilGrid : MonoBehaviour
    {
        [Header("Grid Configuration")]
        [SerializeField] private int gridWidth = 10;
        [SerializeField] private int gridHeight = 10;

        [Header("Default Soil Properties")]
        [SerializeField] private SoilType defaultSoilType = SoilType.Loam;

        private SoilCellState[,] cells;
        private bool isInitialized = false;

        public int Width => gridWidth;
        public int Height => gridHeight;

        /// <summary>
        /// Initialize soil grid to match lawn grid dimensions
        /// </summary>
        public void Initialize()
        {
            if (isInitialized)
            {
                Debug.LogWarning("SoilGrid already initialized!");
                return;
            }

            Debug.Log($"Initializing Soil Grid: {gridWidth}x{gridHeight}");

            cells = new SoilCellState[gridWidth, gridHeight];

            // Create soil cells
            for (int x = 0; x < gridWidth; x++)
            {
                for (int y = 0; y < gridHeight; y++)
                {
                    cells[x, y] = new SoilCellState(x, y, defaultSoilType);
                }
            }

            isInitialized = true;
            Debug.Log("✓ Soil Grid initialized");
        }

        /// <summary>
        /// Update soil state for one tick
        /// </summary>
        public void UpdateTick(int currentTick)
        {
            // TODO: Implement full soil dynamics
            // For now, just simulate basic evaporation and drainage

            float evaporationRate = 0.05f; // mm per tick

            for (int x = 0; x < gridWidth; x++)
            {
                for (int y = 0; y < gridHeight; y++)
                {
                    SoilCellState cell = cells[x, y];

                    // Simple evaporation
                    cell.RemoveWater(evaporationRate);

                    // Drainage (excess water flows away)
                    if (cell.moisturePercent > 100f)
                    {
                        float excess = cell.moisturePercent - 100f;
                        cell.RemoveWater(excess * cell.drainageRate * 0.01f);
                    }

                    // Natural nutrient depletion (very slow)
                    if (currentTick % 96 == 0) // Once per day
                    {
                        cell.ConsumeNutrients(0.05f, 0.01f, 0.02f);
                    }
                }
            }
        }

        /// <summary>
        /// Get soil cell at position
        /// </summary>
        public SoilCellState GetCell(int x, int y)
        {
            if (x < 0 || x >= gridWidth || y < 0 || y >= gridHeight)
                return null;

            return cells[x, y];
        }

        /// <summary>
        /// Get all cells
        /// </summary>
        public SoilCellState[,] GetAllCells()
        {
            return cells;
        }

        /// <summary>
        /// Get average soil moisture
        /// </summary>
        public float GetAverageMoisture()
        {
            float total = 0f;
            for (int x = 0; x < gridWidth; x++)
            {
                for (int y = 0; y < gridHeight; y++)
                {
                    total += cells[x, y].moisturePercent;
                }
            }
            return total / (gridWidth * gridHeight);
        }
    }
}
