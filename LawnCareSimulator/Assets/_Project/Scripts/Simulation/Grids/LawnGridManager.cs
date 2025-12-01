using UnityEngine;

/// <summary>
/// Generates and manages the 10x10 lawn tile grid.
/// Handles tile instantiation and provides grid-based queries.
/// </summary>
public class LawnGridManager : MonoBehaviour
{
    [Header("Grid Settings")]
    [SerializeField] private int gridWidth = 10;
    [SerializeField] private int gridHeight = 10;
    [SerializeField] private float tileSize = 1f;  // 1 meter per tile
    
    [Header("Prefabs")]
    [SerializeField] private GameObject tilePrefab;
    [SerializeField] private Transform gridParent;
    
    [Header("Initial State Variation")]
    [SerializeField] private bool randomizeInitialState = true;
    [SerializeField] private Vector2Int grassHeightRange = new Vector2Int(60, 90);  // mm
    [SerializeField] private Vector2 healthRange = new Vector2(70f, 100f);
    [SerializeField] private float initialWeedChance = 0.1f;  // 10% chance per tile
    
    // Grid storage
    private LawnTileInteractive[,] tileGrid;
    
    // Singleton
    public static LawnGridManager Instance { get; private set; }
    
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }
    }
    
    private void Start()
    {
        GenerateGrid();
    }
    
    /// <summary>
    /// Generate the lawn tile grid.
    /// </summary>
    public void GenerateGrid()
    {
        // Clear existing
        ClearGrid();
        
        // Create grid array
        tileGrid = new LawnTileInteractive[gridWidth, gridHeight];
        
        // Calculate starting position (center the grid)
        Vector3 startPos = transform.position - new Vector3(
            (gridWidth - 1) * tileSize / 2f,
            0f,
            (gridHeight - 1) * tileSize / 2f
        );
        
        // Create parent if needed
        if (gridParent == null)
        {
            GameObject parent = new GameObject("LawnGrid");
            parent.transform.SetParent(transform);
            gridParent = parent.transform;
        }
        
        // Instantiate tiles
        for (int x = 0; x < gridWidth; x++)
        {
            for (int y = 0; y < gridHeight; y++)
            {
                CreateTile(x, y, startPos);
            }
        }
        
        Debug.Log($"LawnGridManager: Generated {gridWidth}x{gridHeight} grid ({gridWidth * gridHeight} tiles)");
    }
    
    private void CreateTile(int x, int y, Vector3 startPos)
    {
        if (tilePrefab == null)
        {
            Debug.LogError("LawnGridManager: No tile prefab assigned!");
            return;
        }
        
        Vector3 position = startPos + new Vector3(x * tileSize, 0f, y * tileSize);
        
        GameObject tileObj = Instantiate(tilePrefab, position, Quaternion.identity, gridParent);
        tileObj.name = $"Tile_{x}_{y}";
        
        // Get or add LawnTileInteractive component
        LawnTileInteractive tile = tileObj.GetComponent<LawnTileInteractive>();
        if (tile == null)
        {
            tile = tileObj.AddComponent<LawnTileInteractive>();
        }
        
        // Initialize tile
        tile.Initialize(x, y);
        
        // Randomize initial state for gameplay variety
        if (randomizeInitialState)
        {
            RandomizeTileState(tile, x, y);
        }
        
        tileGrid[x, y] = tile;
    }
    
    private void RandomizeTileState(LawnTileInteractive tile, int x, int y)
    {
        // Use reflection or public setters to set initial values
        // For now, we'll use serialized fields which can be set via Unity
        
        // Edge tiles tend to be weaker (less irrigation, more traffic)
        bool isEdge = (x == 0 || x == gridWidth - 1 || y == 0 || y == gridHeight - 1);
        float edgePenalty = isEdge ? 0.85f : 1f;
        
        // Calculate random initial values
        // Note: In a real implementation, you'd expose these via properties or methods
        
        // For demonstration, we'll use SendMessage (not recommended for production)
        // In production, add public initialization methods to LawnTileInteractive
        
        // This is a simplified approach - the actual values are set in the prefab
        // and LawnTileInteractive's serialized fields
    }
    
    /// <summary>
    /// Clear all tiles from the grid.
    /// </summary>
    public void ClearGrid()
    {
        if (gridParent != null)
        {
            foreach (Transform child in gridParent)
            {
                Destroy(child.gameObject);
            }
        }
        
        tileGrid = null;
    }
    
    // ==================== GRID QUERIES ====================
    
    /// <summary>
    /// Get tile at grid coordinates.
    /// </summary>
    public LawnTileInteractive GetTile(int x, int y)
    {
        if (tileGrid == null) return null;
        if (x < 0 || x >= gridWidth || y < 0 || y >= gridHeight) return null;
        
        return tileGrid[x, y];
    }
    
    /// <summary>
    /// Get tile at world position.
    /// </summary>
    public LawnTileInteractive GetTileAtPosition(Vector3 worldPos)
    {
        Vector2Int gridPos = WorldToGrid(worldPos);
        return GetTile(gridPos.x, gridPos.y);
    }
    
    /// <summary>
    /// Convert world position to grid coordinates.
    /// </summary>
    public Vector2Int WorldToGrid(Vector3 worldPos)
    {
        Vector3 localPos = worldPos - transform.position;
        
        // Offset for centered grid
        localPos.x += (gridWidth - 1) * tileSize / 2f;
        localPos.z += (gridHeight - 1) * tileSize / 2f;
        
        int x = Mathf.RoundToInt(localPos.x / tileSize);
        int y = Mathf.RoundToInt(localPos.z / tileSize);
        
        return new Vector2Int(x, y);
    }
    
    /// <summary>
    /// Convert grid coordinates to world position.
    /// </summary>
    public Vector3 GridToWorld(int x, int y)
    {
        Vector3 startPos = transform.position - new Vector3(
            (gridWidth - 1) * tileSize / 2f,
            0f,
            (gridHeight - 1) * tileSize / 2f
        );
        
        return startPos + new Vector3(x * tileSize, 0f, y * tileSize);
    }
    
    /// <summary>
    /// Get all neighboring tiles (including diagonals).
    /// </summary>
    public LawnTileInteractive[] GetNeighbors(int x, int y, bool includeDiagonals = true)
    {
        System.Collections.Generic.List<LawnTileInteractive> neighbors = 
            new System.Collections.Generic.List<LawnTileInteractive>();
        
        int[,] offsets = includeDiagonals
            ? new int[,] { {-1,-1}, {0,-1}, {1,-1}, {-1,0}, {1,0}, {-1,1}, {0,1}, {1,1} }
            : new int[,] { {0,-1}, {-1,0}, {1,0}, {0,1} };
        
        for (int i = 0; i < offsets.GetLength(0); i++)
        {
            int nx = x + offsets[i, 0];
            int ny = y + offsets[i, 1];
            
            LawnTileInteractive neighbor = GetTile(nx, ny);
            if (neighbor != null)
            {
                neighbors.Add(neighbor);
            }
        }
        
        return neighbors.ToArray();
    }
    
    /// <summary>
    /// Get all tiles in a rectangular area.
    /// </summary>
    public LawnTileInteractive[] GetTilesInArea(int startX, int startY, int width, int height)
    {
        System.Collections.Generic.List<LawnTileInteractive> tiles = 
            new System.Collections.Generic.List<LawnTileInteractive>();
        
        for (int x = startX; x < startX + width; x++)
        {
            for (int y = startY; y < startY + height; y++)
            {
                LawnTileInteractive tile = GetTile(x, y);
                if (tile != null)
                {
                    tiles.Add(tile);
                }
            }
        }
        
        return tiles.ToArray();
    }
    
    /// <summary>
    /// Get all tiles in the grid.
    /// </summary>
    public LawnTileInteractive[] GetAllTiles()
    {
        return GetTilesInArea(0, 0, gridWidth, gridHeight);
    }
    
    // ==================== LAWN STATISTICS ====================
    
    /// <summary>
    /// Calculate average grass health across all tiles.
    /// </summary>
    public float GetAverageHealth()
    {
        if (tileGrid == null) return 0f;
        
        float totalHealth = 0f;
        int count = 0;
        
        foreach (var tile in tileGrid)
        {
            if (tile != null)
            {
                totalHealth += tile.GetGrassHealth();
                count++;
            }
        }
        
        return count > 0 ? totalHealth / count : 0f;
    }
    
    /// <summary>
    /// Calculate total weed pressure across all tiles.
    /// </summary>
    public float GetTotalWeedPressure()
    {
        if (tileGrid == null) return 0f;
        
        float totalPressure = 0f;
        
        foreach (var tile in tileGrid)
        {
            if (tile != null)
            {
                totalPressure += tile.GetCrabgrassPressure();
            }
        }
        
        return totalPressure;
    }
    
    /// <summary>
    /// Count tiles with preemergent barrier active.
    /// </summary>
    public int GetProtectedTileCount()
    {
        if (tileGrid == null) return 0;
        
        int count = 0;
        
        foreach (var tile in tileGrid)
        {
            if (tile != null && tile.HasPreemergentBarrier())
            {
                count++;
            }
        }
        
        return count;
    }
    
    /// <summary>
    /// Count tiles that need mowing (above target height).
    /// </summary>
    public int GetTilesNeedingMow(int targetHeightMM = 75)
    {
        if (tileGrid == null) return 0;
        
        int count = 0;
        
        foreach (var tile in tileGrid)
        {
            if (tile != null && tile.GetGrassHeightMM() > targetHeightMM + 25)
            {
                count++;
            }
        }
        
        return count;
    }
    
    // ==================== GETTERS ====================
    
    public int GetGridWidth() => gridWidth;
    public int GetGridHeight() => gridHeight;
    public float GetTileSize() => tileSize;
    public int GetTotalTileCount() => gridWidth * gridHeight;
}
