using UnityEngine;
using System.Collections.Generic;

namespace LawnCareSimulator.Simulation
{
    /// <summary>
    /// Manages the 2D grid of grass cells that make up the lawn.
    /// Handles initialization, cell access, and bulk operations.
    /// </summary>
    public class LawnGrid : MonoBehaviour
    {
        [Header("Grid Configuration")]
        [Tooltip("Grid width in cells")]
        [SerializeField] private int gridWidth = 20;

        [Tooltip("Grid height in cells")]
        [SerializeField] private int gridHeight = 20;

        [Tooltip("Size of each cell in meters")]
        [SerializeField] private float cellSizeMeters = 1f;

        [Header("Default Grass")]
        [Tooltip("Default grass species for new cells")]
        [SerializeField] private string defaultSpeciesId = "kentucky_bluegrass";

        [Tooltip("Start with mature grass (for testing)")]
        [SerializeField] private bool startMature = false;

        // Grid data
        private GrassCellState[,] cells;
        private bool isInitialized = false;

        // Properties
        public int Width => gridWidth;
        public int Height => gridHeight;
        public float CellSize => cellSizeMeters;
        public bool IsInitialized => isInitialized;

        /// <summary>
        /// Initialize the lawn grid
        /// </summary>
        public void Initialize()
        {
            if (isInitialized)
            {
                Debug.LogWarning("LawnGrid already initialized!");
                return;
            }

            Debug.Log($"Initializing Lawn Grid: {gridWidth}x{gridHeight} ({gridWidth * gridHeight} cells)");

            // Create grid
            cells = new GrassCellState[gridWidth, gridHeight];

            // Populate cells
            for (int x = 0; x < gridWidth; x++)
            {
                for (int y = 0; y < gridHeight; y++)
                {
                    cells[x, y] = new GrassCellState(x, y, defaultSpeciesId);

                    // If starting mature, set appropriate values
                    if (startMature)
                    {
                        cells[x, y].lifecycle = PlantLifecycle.Mature;
                        cells[x, y].heightMm = 70f;
                        cells[x, y].densityPercent = 80f;
                        cells[x, y].healthPercent = 85f;
                        cells[x, y].rootHealthPercent = 100f;
                        cells[x, y].ageInTicks = 96 * 60; // 60 days old
                    }
                }
            }

            isInitialized = true;
            Debug.Log("✓ Lawn Grid initialized successfully");
        }

        /// <summary>
        /// Get cell at specific grid coordinates
        /// </summary>
        public GrassCellState GetCell(int x, int y)
        {
            if (!IsValidPosition(x, y))
            {
                Debug.LogWarning($"Invalid grid position: ({x}, {y})");
                return null;
            }

            return cells[x, y];
        }

        /// <summary>
        /// Get all cells (returns reference to array)
        /// </summary>
        public GrassCellState[,] GetAllCells()
        {
            return cells;
        }

        /// <summary>
        /// Check if grid position is valid
        /// </summary>
        public bool IsValidPosition(int x, int y)
        {
            return x >= 0 && x < gridWidth && y >= 0 && y < gridHeight;
        }

        /// <summary>
        /// Get world position from grid coordinates
        /// </summary>
        public Vector3 GridToWorldPosition(int x, int y)
        {
            return new Vector3(x * cellSizeMeters, 0f, y * cellSizeMeters);
        }

        /// <summary>
        /// Get grid coordinates from world position
        /// </summary>
        public Vector2Int WorldToGridPosition(Vector3 worldPos)
        {
            int x = Mathf.FloorToInt(worldPos.x / cellSizeMeters);
            int y = Mathf.FloorToInt(worldPos.z / cellSizeMeters);
            return new Vector2Int(x, y);
        }

        /// <summary>
        /// Get all neighbors of a cell (4-directional)
        /// </summary>
        public List<GrassCellState> GetNeighbors(int x, int y, bool includeDiagonals = false)
        {
            List<GrassCellState> neighbors = new List<GrassCellState>();

            // Cardinal directions
            if (IsValidPosition(x - 1, y)) neighbors.Add(cells[x - 1, y]);
            if (IsValidPosition(x + 1, y)) neighbors.Add(cells[x + 1, y]);
            if (IsValidPosition(x, y - 1)) neighbors.Add(cells[x, y - 1]);
            if (IsValidPosition(x, y + 1)) neighbors.Add(cells[x, y + 1]);

            if (includeDiagonals)
            {
                if (IsValidPosition(x - 1, y - 1)) neighbors.Add(cells[x - 1, y - 1]);
                if (IsValidPosition(x + 1, y - 1)) neighbors.Add(cells[x + 1, y - 1]);
                if (IsValidPosition(x - 1, y + 1)) neighbors.Add(cells[x - 1, y + 1]);
                if (IsValidPosition(x + 1, y + 1)) neighbors.Add(cells[x + 1, y + 1]);
            }

            return neighbors;
        }

        /// <summary>
        /// Get all cells within a radius
        /// </summary>
        public List<GrassCellState> GetCellsInRadius(int centerX, int centerY, int radius)
        {
            List<GrassCellState> cellsInRadius = new List<GrassCellState>();

            for (int x = centerX - radius; x <= centerX + radius; x++)
            {
                for (int y = centerY - radius; y <= centerY + radius; y++)
                {
                    if (IsValidPosition(x, y))
                    {
                        // Check if within circular radius
                        float distance = Vector2.Distance(new Vector2(centerX, centerY), new Vector2(x, y));
                        if (distance <= radius)
                        {
                            cellsInRadius.Add(cells[x, y]);
                        }
                    }
                }
            }

            return cellsInRadius;
        }

        /// <summary>
        /// Get cells within a world-space circle
        /// </summary>
        public List<GrassCellState> GetCellsInWorldRadius(Vector3 worldPos, float radiusMeters)
        {
            Vector2Int gridCenter = WorldToGridPosition(worldPos);
            int cellRadius = Mathf.CeilToInt(radiusMeters / cellSizeMeters);
            return GetCellsInRadius(gridCenter.x, gridCenter.y, cellRadius);
        }

        /// <summary>
        /// Get total number of cells
        /// </summary>
        public int GetTotalCells()
        {
            return gridWidth * gridHeight;
        }

        /// <summary>
        /// Get number of alive cells
        /// </summary>
        public int GetAliveCellCount()
        {
            int count = 0;
            for (int x = 0; x < gridWidth; x++)
            {
                for (int y = 0; y < gridHeight; y++)
                {
                    if (cells[x, y].IsAlive())
                        count++;
                }
            }
            return count;
        }

        /// <summary>
        /// Get average grass height across grid
        /// </summary>
        public float GetAverageHeight()
        {
            float total = 0f;
            int count = 0;

            for (int x = 0; x < gridWidth; x++)
            {
                for (int y = 0; y < gridHeight; y++)
                {
                    if (cells[x, y].IsAlive())
                    {
                        total += cells[x, y].heightMm;
                        count++;
                    }
                }
            }

            return count > 0 ? total / count : 0f;
        }

        /// <summary>
        /// Get average health across grid
        /// </summary>
        public float GetAverageHealth()
        {
            float total = 0f;
            int count = 0;

            for (int x = 0; x < gridWidth; x++)
            {
                for (int y = 0; y < gridHeight; y++)
                {
                    if (cells[x, y].IsAlive())
                    {
                        total += cells[x, y].healthPercent;
                        count++;
                    }
                }
            }

            return count > 0 ? total / count : 0f;
        }

        /// <summary>
        /// Apply mowing to cells in area
        /// </summary>
        public void MowArea(Vector3 worldPos, float radiusMeters, float targetHeightMm)
        {
            List<GrassCellState> cellsToMow = GetCellsInWorldRadius(worldPos, radiusMeters);

            foreach (var cell in cellsToMow)
            {
                if (cell.heightMm > targetHeightMm)
                {
                    float removedHeight = cell.heightMm - targetHeightMm;
                    float removedPercent = removedHeight / cell.heightMm;

                    // Apply one-third rule penalty
                    if (removedPercent > 0.33f)
                    {
                        float penalty = (removedPercent - 0.33f) * 50f;
                        cell.healthPercent -= penalty;
                        cell.healthPercent = Mathf.Max(0f, cell.healthPercent);
                    }

                    cell.heightMm = targetHeightMm;
                    cell.ticksSinceLastMow = 0;
                }
            }
        }

        /// <summary>
        /// Water cells in area
        /// </summary>
        public void WaterArea(Vector3 worldPos, float radiusMeters, float amountMm, SoilGrid soilGrid)
        {
            List<GrassCellState> cellsToWater = GetCellsInWorldRadius(worldPos, radiusMeters);

            foreach (var cell in cellsToWater)
            {
                SoilCellState soil = soilGrid?.GetCell(cell.x, cell.y);
                if (soil != null)
                {
                    soil.AddWater(amountMm);
                }

                cell.ticksSinceLastWater = 0;
            }
        }

        /// <summary>
        /// Plant grass seeds in area
        /// </summary>
        public void PlantSeeds(Vector3 worldPos, float radiusMeters, string speciesId)
        {
            List<GrassCellState> cellsToPlant = GetCellsInWorldRadius(worldPos, radiusMeters);

            foreach (var cell in cellsToPlant)
            {
                cell.speciesId = speciesId;
                cell.lifecycle = PlantLifecycle.Seed;
                cell.ageInTicks = 0;
                cell.heightMm = 0f;
                cell.densityPercent = 0f;
                cell.healthPercent = 100f;
            }
        }

        /// <summary>
        /// Visualize grid in editor (Gizmos)
        /// </summary>
        private void OnDrawGizmos()
        {
            if (!Application.isPlaying || cells == null) return;

            // Draw grid cells
            for (int x = 0; x < gridWidth; x++)
            {
                for (int y = 0; y < gridHeight; y++)
                {
                    Vector3 worldPos = GridToWorldPosition(x, y);
                    Vector3 cellCenter = worldPos + new Vector3(cellSizeMeters / 2f, 0f, cellSizeMeters / 2f);

                    // Color based on health
                    GrassCellState cell = cells[x, y];
                    if (cell != null && cell.IsAlive())
                    {
                        float healthFactor = cell.healthPercent / 100f;
                        Gizmos.color = new Color(1f - healthFactor, healthFactor, 0f, 0.3f);
                    }
                    else
                    {
                        Gizmos.color = new Color(0.5f, 0.5f, 0.5f, 0.1f);
                    }

                    Gizmos.DrawCube(cellCenter, new Vector3(cellSizeMeters * 0.9f, 0.1f, cellSizeMeters * 0.9f));
                }
            }
        }
    }
}
