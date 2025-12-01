using UnityEngine;
using Unity.Mathematics;
using Unity.Collections;

namespace LawnCareSimulator.Rendering
{
    /// <summary>
    /// High-quality grass renderer using GPU instancing
    /// Adapted for existing LawnGrid and GrassCellState structure
    /// Lawn Mowing Simulator quality visuals
    /// </summary>
    [RequireComponent(typeof(LawnCareSimulator.Simulation.LawnGrid))]
    public class GrassRenderer : MonoBehaviour
    {
        [Header("Grass Mesh Settings")]
        [SerializeField] private Mesh grassBladeMesh;
        [SerializeField] private Material grassMaterial;
        [Range(20, 100)]
        [SerializeField] private int bladesPerCell = 30; // Density (Reduced for larger grids)
        
        [Header("Visual Quality")]
        [Tooltip("Scale factor for grass height (1.0 = realistic)")]
        [Range(0.5f, 2f)]
        [SerializeField] private float grassHeightScale = 0.01f; // mm to world units (10mm = 0.01 units)
        
        [Tooltip("Random height variation per blade")]
        [Range(0f, 0.3f)]
        [SerializeField] private float heightVariation = 0.2f;
        
        [Tooltip("Random blade bend/rotation")]
        [Range(0f, 0.5f)]
        [SerializeField] private float bendVariation = 0.2f;
        
        [Header("Color Settings")]
        [SerializeField] private Color healthyGrassColor = new Color(0.2f, 0.7f, 0.3f);
        [SerializeField] private Color stressedGrassColor = new Color(0.6f, 0.6f, 0.3f);
        [SerializeField] private Color deadGrassColor = new Color(0.5f, 0.4f, 0.2f);
        [SerializeField] private float colorVariation = 0.15f;
        
        [Header("Lifecycle Colors")]
        [SerializeField] private Color seedColor = new Color(0.4f, 0.3f, 0.2f); // Brown soil
        [SerializeField] private Color germinatingColor = new Color(0.6f, 0.7f, 0.4f); // Light green
        [SerializeField] private Color establishingColor = new Color(0.3f, 0.7f, 0.3f); // Medium green

        [SerializeField] private Color dormantColor = new Color(0.6f, 0.5f, 0.3f); // Brown-yellow
        
        [Header("Weed Visualization")]
        [SerializeField] private Color weedColor = new Color(0.6f, 0.8f, 0.2f); // Lime green
        [SerializeField] private Color severeWeedColor = new Color(0.55f, 0.5f, 0.3f); // Brownish/Tan (choked out)
        [Range(0f, 1f)]
        [SerializeField] private float weedColorBlendStrength = 0.8f;
        
        [Header("Wind Animation")]
        [Range(0f, 2f)]
        [SerializeField] private float windSpeed = 1f;
        [Range(0f, 1f)]
        [SerializeField] private float windStrength = 0.15f;
        [Range(1f, 10f)]
        [SerializeField] private float windScale = 5f;
        
        [Header("Performance")]
        [SerializeField] private bool useGPUInstancing = true;
        [SerializeField] private int maxInstancesPerBatch = 1023;
        
        [Header("Debug")]
        [SerializeField] private bool showDebugInfo = true;
        
        // Instancing data
        private Matrix4x4[][] instanceMatrices;
        private Vector4[][] instanceColors;
        private MaterialPropertyBlock[] propertyBlocks;
        private int totalBatches;
        
        // References
        private LawnCareSimulator.Simulation.LawnGrid lawnGrid;
        private Camera mainCamera;
        
        // Cached blade data
        private struct BladeData
        {
            public Vector3 position;
            public float randomValue;
            public int gridX;
            public int gridY;
        }
        private BladeData[] bladeData;
        
        private bool isInitialized = false;
        
        /// <summary>
        /// Initialize the grass renderer (called by GameManager)
        /// </summary>
        public void Initialize()
        {
            lawnGrid = GetComponent<LawnCareSimulator.Simulation.LawnGrid>();
            mainCamera = Camera.main;
            
            // Wait for LawnGrid to initialize
            if (!lawnGrid.IsInitialized)
            {
                Debug.LogWarning("GrassRenderer: LawnGrid not initialized yet, waiting...");
                Invoke(nameof(DelayedInitialize), 0.5f);
            }
            else
            {
                InitializeRenderer();
            }
        }
        
        void DelayedInitialize()
        {
            if (lawnGrid.IsInitialized)
            {
                InitializeRenderer();
            }
            else
            {
                Debug.LogError("GrassRenderer: LawnGrid failed to initialize!");
            }
        }
        
        void InitializeRenderer()
        {
            if (grassBladeMesh == null)
            {
                CreateDefaultGrassBlade();
            }
            
            if (grassMaterial == null)
            {
                CreateDefaultGrassMaterial();
            }
            
            GenerateGrassInstances();
            isInitialized = true;
        }
        
        void GenerateGrassInstances()
        {
            int gridWidth = lawnGrid.Width;
            int gridHeight = lawnGrid.Height;
            float cellSize = lawnGrid.CellSize;
            
            int totalBlades = gridWidth * gridHeight * bladesPerCell;
            totalBatches = Mathf.CeilToInt((float)totalBlades / maxInstancesPerBatch);
            
            // Initialize arrays
            instanceMatrices = new Matrix4x4[totalBatches][];
            instanceColors = new Vector4[totalBatches][];
            propertyBlocks = new MaterialPropertyBlock[totalBatches];
            bladeData = new BladeData[totalBlades];
            
            Unity.Mathematics.Random random = new Unity.Mathematics.Random(1234);
            int bladeIndex = 0;
            
            // Generate blade positions for each cell
            for (int x = 0; x < gridWidth; x++)
            {
                for (int y = 0; y < gridHeight; y++)
                {
                    Vector3 cellWorldPos = lawnGrid.GridToWorldPosition(x, y);
                    
                    // Place multiple blades in this cell
                    for (int b = 0; b < bladesPerCell; b++)
                    {
                        // Random position within cell
                        float offsetX = random.NextFloat(-cellSize * 0.45f, cellSize * 0.45f);
                        float offsetZ = random.NextFloat(-cellSize * 0.45f, cellSize * 0.45f);
                        
                        bladeData[bladeIndex] = new BladeData
                        {
                            position = cellWorldPos + new Vector3(offsetX, 0, offsetZ),
                            randomValue = random.NextFloat(0f, 1f),
                            gridX = x,
                            gridY = y
                        };
                        
                        bladeIndex++;
                    }
                }
            }
            
            // Initialize batches
            for (int batch = 0; batch < totalBatches; batch++)
            {
                int bladesInBatch = Mathf.Min(maxInstancesPerBatch, totalBlades - (batch * maxInstancesPerBatch));
                instanceMatrices[batch] = new Matrix4x4[bladesInBatch];
                instanceColors[batch] = new Vector4[bladesInBatch];
                propertyBlocks[batch] = new MaterialPropertyBlock();
            }
            
            if (showDebugInfo)
            {
                Debug.Log($"✓ Generated {totalBlades:N0} grass blades in {totalBatches} batches");
                Debug.Log($"  Grid: {gridWidth}x{gridHeight}, Density: {bladesPerCell} blades/cell");
            }
        }
        
        void Update()
        {
            if (!isInitialized || lawnGrid == null || bladeData == null) return;
            
            UpdateGrassInstances();
            RenderGrass();
        }
        
        /// <summary>
        /// Update grass visuals (called by GameManager when not time-lapsing)
        /// </summary>
        public void UpdateVisuals()
        {
            if (!isInitialized || lawnGrid == null || bladeData == null) return;
            
            UpdateGrassInstances();
        }
        
        void LateUpdate()
        {
            // Always render, even during time-lapse
            if (isInitialized)
            {
                RenderGrass();
            }
        }
        
        void UpdateGrassInstances()
        {
            float time = Time.time;
            
            for (int i = 0; i < bladeData.Length; i++)
            {
                BladeData blade = bladeData[i];
                
                // Calculate batch indices once
                int batchIndex = i / maxInstancesPerBatch;
                int indexInBatch = i % maxInstancesPerBatch;
                
                // Get cell data
                var cell = lawnGrid.GetCell(blade.gridX, blade.gridY);
                if (cell == null || !cell.IsAlive())
                {
                    // Hide dead/invalid cells by scaling to zero
                    instanceMatrices[batchIndex][indexInBatch] = Matrix4x4.Scale(Vector3.zero);
                    continue;
                }
                
                // Get grass properties from cell
                float heightMm = cell.heightMm;
                float healthPercent = cell.healthPercent;
                float densityPercent = cell.densityPercent;
                
                // Convert height from mm to world units
                float worldHeight = heightMm * grassHeightScale;
                
                // Apply random height variation
                float bladeHeight = worldHeight * (1f + (blade.randomValue - 0.5f) * heightVariation);
                bladeHeight = Mathf.Max(0.001f, bladeHeight); // Minimum visible height
                
                // Wind animation (stronger for taller grass)
                float windPhase = (blade.position.x + blade.position.z) * windScale + time * windSpeed;
                float windBend = Mathf.Sin(windPhase) * windStrength * Mathf.Sqrt(bladeHeight);
                float windBend2 = Mathf.Cos(windPhase * 1.3f + 2.1f) * windStrength * 0.5f * Mathf.Sqrt(bladeHeight);
                
                // Random rotation
                float rotation = blade.randomValue * 360f;
                
                // Build transformation matrix
                Vector3 position = blade.position;
                Quaternion rotationQuat = Quaternion.Euler(windBend * 15f, rotation, windBend2 * 10f);
                Vector3 scale = new Vector3(0.02f, bladeHeight * 0.1f, 0.02f);
                
                instanceMatrices[batchIndex][indexInBatch] = Matrix4x4.TRS(position, rotationQuat, scale);
                
                // Determine color based on lifecycle and health
                Color baseColor = GetGrassColorForCell(cell);
                
                // Apply health-based color shift
                float healthFactor = healthPercent / 100f;
                Color finalColor = Color.Lerp(deadGrassColor, baseColor, healthFactor);
                
                // Apply weed infestation color
                if (cell.weedState != null && cell.weedState.crabgrassDensity > 0)
                {
                    float weedDensity = cell.weedState.crabgrassDensity;
                    
                    // Blend towards weed color
                    Color targetWeedColor = weedDensity > 0.7f ? severeWeedColor : weedColor;
                    float blendFactor = Mathf.Clamp01(weedDensity * weedColorBlendStrength);
                    
                    finalColor = Color.Lerp(finalColor, targetWeedColor, blendFactor);
                }
                
                // Add per-blade color variation
                Color bladeColor = finalColor * (1f + (blade.randomValue - 0.5f) * colorVariation);
                
                instanceColors[batchIndex][indexInBatch] = bladeColor;
            }
            
            // Update property blocks with colors
            for (int batch = 0; batch < totalBatches; batch++)
            {
                propertyBlocks[batch].SetVectorArray("_Color", instanceColors[batch]);
            }
        }
        
        Color GetGrassColorForCell(LawnCareSimulator.Simulation.GrassCellState cell)
        {
            switch (cell.lifecycle)
            {
                case LawnCareSimulator.Simulation.PlantLifecycle.Seed:
                    return seedColor;
                    
                case LawnCareSimulator.Simulation.PlantLifecycle.Germinating:
                    return germinatingColor;
                    
                case LawnCareSimulator.Simulation.PlantLifecycle.Establishing:
                    return establishingColor;
                    
                case LawnCareSimulator.Simulation.PlantLifecycle.Mature:
                    return healthyGrassColor;
                    
                case LawnCareSimulator.Simulation.PlantLifecycle.Stressed:
                    return stressedGrassColor;
                    
                case LawnCareSimulator.Simulation.PlantLifecycle.Dormant:
                    return dormantColor;
                    
                case LawnCareSimulator.Simulation.PlantLifecycle.Dead:
                    return deadGrassColor;
                    
                default:
                    return healthyGrassColor;
            }
        }
        
        void RenderGrass()
        {
            if (!useGPUInstancing || grassMaterial == null || grassBladeMesh == null)
                return;
            
            for (int batch = 0; batch < totalBatches; batch++)
            {
                Graphics.DrawMeshInstanced(
                    grassBladeMesh,
                    0,
                    grassMaterial,
                    instanceMatrices[batch],
                    instanceMatrices[batch].Length,
                    propertyBlocks[batch],
                    UnityEngine.Rendering.ShadowCastingMode.On,
                    true,
                    gameObject.layer
                );
            }
        }
        
        void CreateDefaultGrassBlade()
        {
            grassBladeMesh = new Mesh();
            grassBladeMesh.name = "GrassBlade";
            
            // Tapered blade shape (wider at base, narrow at tip)
            Vector3[] vertices = new Vector3[]
            {
                new Vector3(-0.5f, 0f, 0f),   // Bottom left
                new Vector3(0.5f, 0f, 0f),    // Bottom right
                new Vector3(-0.3f, 0.7f, 0f), // Mid left
                new Vector3(0.3f, 0.7f, 0f),  // Mid right
                new Vector3(-0.15f, 1f, 0f),  // Upper left
                new Vector3(0.15f, 1f, 0f),   // Upper right
                new Vector3(0f, 1.2f, 0f)     // Tip
            };
            
            int[] triangles = new int[]
            {
                0, 2, 1,  // Bottom section
                1, 2, 3,
                2, 4, 3,  // Middle section
                3, 4, 5,
                4, 6, 5   // Top section
            };
            
            Vector2[] uvs = new Vector2[]
            {
                new Vector2(0, 0),
                new Vector2(1, 0),
                new Vector2(0, 0.5f),
                new Vector2(1, 0.5f),
                new Vector2(0, 0.8f),
                new Vector2(1, 0.8f),
                new Vector2(0.5f, 1)
            };
            
            grassBladeMesh.vertices = vertices;
            grassBladeMesh.triangles = triangles;
            grassBladeMesh.uv = uvs;
            grassBladeMesh.RecalculateNormals();
            grassBladeMesh.RecalculateBounds();
            
            Debug.Log("✓ Created default grass blade mesh");
        }
        
        void CreateDefaultGrassMaterial()
        {
            grassMaterial = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            grassMaterial.name = "DefaultGrassMaterial";
            grassMaterial.color = healthyGrassColor;
            grassMaterial.SetFloat("_Smoothness", 0.2f);
            grassMaterial.enableInstancing = true;
            
            Debug.Log("✓ Created default grass material");
        }
        
        void OnDestroy()
        {
            if (grassBladeMesh != null && grassBladeMesh.name == "GrassBlade")
            {
                Destroy(grassBladeMesh);
            }
            
            if (grassMaterial != null && grassMaterial.name == "DefaultGrassMaterial")
            {
                Destroy(grassMaterial);
            }
        }
        
        // Debug visualization
        void OnGUI()
        {
            if (!showDebugInfo || !isInitialized) return;
            
            GUIStyle style = new GUIStyle();
            style.normal.textColor = Color.white;
            style.fontSize = 14;
            
            int y = 10;
            GUI.Label(new Rect(10, y, 400, 20), $"Grass Renderer: {bladeData.Length:N0} blades", style);
            y += 20;
            GUI.Label(new Rect(10, y, 400, 20), $"Batches: {totalBatches}", style);
            y += 20;
            GUI.Label(new Rect(10, y, 400, 20), $"Avg Height: {lawnGrid.GetAverageHeight():F1}mm", style);
            y += 20;
            GUI.Label(new Rect(10, y, 400, 20), $"Avg Health: {lawnGrid.GetAverageHealth():F0}%", style);
        }
    }
}
