using UnityEngine;
using System.Collections.Generic;
using LawnCareSimulator.Simulation;

namespace LawnCareSimulator.Rendering
{
    /// <summary>
    /// Renders weeds (specifically Crabgrass) using GPU Instancing.
    /// Supports growth stages, visual variation, and LOD culling.
    /// </summary>
    [RequireComponent(typeof(LawnGrid))]
    public class WeedRenderer : MonoBehaviour
    {
        [Header("Weed Resources")]
        [Tooltip("Mesh for young/small weeds")]
        [SerializeField] private Mesh weedMeshStage1;
        [Tooltip("Mesh for medium weeds")]
        [SerializeField] private Mesh weedMeshStage2;
        [Tooltip("Mesh for mature/large weeds")]
        [SerializeField] private Mesh weedMeshStage3;
        
        [SerializeField] private Material weedMaterial;

        [Header("Appearance")]
        [SerializeField] private Color healthyWeedColor = new Color(0.4f, 0.8f, 0.2f);
        [SerializeField] private Color dyingWeedColor = new Color(0.6f, 0.5f, 0.3f);
        [SerializeField] private Color dryWeedColor = new Color(0.55f, 0.5f, 0.2f);
        
        [Tooltip("Random visual variation")]
        [Range(0f, 1f)] 
        [SerializeField] private float sizeVariation = 0.2f;
        
        [Range(0f, 360f)]
        [SerializeField] private float rotationVariation = 360f;

        [Header("LOD Settings")]
        [Tooltip("Distance to start culling weeds")]
        [SerializeField] private float cullingDistance = 40f;
        
        [Tooltip("Distance to switch to lower LOD (if implemented) or reduce density")]
        [SerializeField] private float lodDistance = 20f;

        [Tooltip("Maximum weed instances to render per batch")]
        [SerializeField] private int maxInstancesPerBatch = 1023;

        // Internal State
        private LawnGrid lawnGrid;
        private Camera mainCamera;
        private bool isInitialized = false;

        // Instancing Data
        // We separate batches by mesh type (Stage 1, 2, 3) to minimize draw calls while respecting stages
        private List<Matrix4x4[]> batchesStage1 = new List<Matrix4x4[]>();
        private List<Vector4[]> colorsStage1 = new List<Vector4[]>();
        private List<Matrix4x4[]> batchesStage2 = new List<Matrix4x4[]>();
        private List<Vector4[]> colorsStage2 = new List<Vector4[]>();
        private List<Matrix4x4[]> batchesStage3 = new List<Matrix4x4[]>();
        private List<Vector4[]> colorsStage3 = new List<Vector4[]>();
        
        private MaterialPropertyBlock propertyBlock;

        // Scratch lists to build batches each frame/update
        private List<Matrix4x4> scratchMatrices1 = new List<Matrix4x4>();
        private List<Vector4> scratchColors1 = new List<Vector4>();
        
        private List<Matrix4x4> scratchMatrices2 = new List<Matrix4x4>();
        private List<Vector4> scratchColors2 = new List<Vector4>();
        
        private List<Matrix4x4> scratchMatrices3 = new List<Matrix4x4>();
        private List<Vector4> scratchColors3 = new List<Vector4>();

        private void Start()
        {
            Initialize();
        }

        public void Initialize()
        {
            lawnGrid = GetComponent<LawnGrid>();
            mainCamera = Camera.main;
            propertyBlock = new MaterialPropertyBlock();

            if (lawnGrid == null)
            {
                Debug.LogError("WeedRenderer: Missing LawnGrid reference!");
                return;
            }

            // Create procedural meshes if none assigned
            if (weedMeshStage1 == null) weedMeshStage1 = GenerateProceduralWeedMesh(0.5f, 3);
            if (weedMeshStage2 == null) weedMeshStage2 = GenerateProceduralWeedMesh(0.8f, 5);
            if (weedMeshStage3 == null) weedMeshStage3 = GenerateProceduralWeedMesh(1.2f, 7);

            if (weedMaterial == null)
            {
                weedMaterial = new Material(Shader.Find("Universal Render Pipeline/Lit"));
                weedMaterial.color = healthyWeedColor;
                weedMaterial.enableInstancing = true;
            }

            isInitialized = true;
        }

        private void LateUpdate()
        {
            if (!isInitialized || lawnGrid == null) return;

            UpdateWeedInstances();
            RenderBatches();
        }

        /// <summary>
        /// Rebuilds the instance lists based on current grid state
        /// </summary>
        private void UpdateWeedInstances()
        {
            scratchMatrices1.Clear();
            scratchColors1.Clear();
            scratchMatrices2.Clear();
            scratchColors2.Clear();
            scratchMatrices3.Clear();
            scratchColors3.Clear();

            Vector3 camPos = mainCamera.transform.position;
            
            // Iterate through all cells
            // Optimization: In a real scenario, we might only iterate visible chunks
            GrassCellState[,] cells = lawnGrid.GetAllCells();
            int width = cells.GetLength(0);
            int height = cells.GetLength(1);

            for (int x = 0; x < width; x++)
            {
                for (int y = 0; y < height; y++)
                {
                    GrassCellState cell = cells[x, y];
                    if (cell == null || cell.weedState == null || !cell.weedState.hasGerminated) continue;

                    // Check simple culling distance
                    Vector3 cellWorldPos = lawnGrid.GridToWorldPosition(x, y);
                    float distSqr = (cellWorldPos - camPos).sqrMagnitude;
                    if (distSqr > cullingDistance * cullingDistance) continue;

                    WeedState weed = cell.weedState;
                    float density = weed.crabgrassDensity; // 0 to 1+

                    // Only render if density is significant
                    if (density <= 0.05f) continue;

                    // Determine Stage based on biomass/age
                    // Arbitrary thresholds for visualization
                    int stage = 1;
                    if (weed.weedBiomass > 2.0f) stage = 3;
                    else if (weed.weedBiomass > 0.5f) stage = 2;

                    // Determine Count based on density (LOD: reduce count at distance)
                    int count = Mathf.CeilToInt(density * 5f); // Max 5 weeds per cell visually
                    if (distSqr > lodDistance * lodDistance) count = Mathf.Max(1, count / 2);

                    // Deterministic seed for this cell so weeds don't jitter
                    UnityEngine.Random.InitState(x * 10000 + y);

                    for (int i = 0; i < count; i++)
                    {
                        // Random pos in cell
                        float cellSize = lawnGrid.CellSize;
                        Vector3 pos = cellWorldPos + new Vector3(
                            UnityEngine.Random.Range(0f, cellSize),
                            0f,
                            UnityEngine.Random.Range(0f, cellSize)
                        );

                        // Rotation & Scale
                        Quaternion rot = Quaternion.Euler(0, UnityEngine.Random.Range(0, rotationVariation), 0);
                        
                        float scaleBase = 1f;
                        // Stage 1 is smaller
                        if (stage == 1) scaleBase = 0.4f;
                        else if (stage == 2) scaleBase = 0.7f;
                        else scaleBase = 1.0f;

                        float randomScale = 1f + UnityEngine.Random.Range(-sizeVariation, sizeVariation);
                        Vector3 scale = Vector3.one * scaleBase * randomScale;

                        // Matrix
                        Matrix4x4 mat = Matrix4x4.TRS(pos, rot, scale);

                        // Color (Brown if dying from herbicide)
                        // Assuming herbicide reduces density/biomass, but let's look at preemergent/postemergent logic?
                        // If density is dropping rapidly or is low but old, it might be dying. 
                        // For now, just interpolate healthy to dry based on general health (not explicitly tracked on weeds, assuming healthy unless stated)
                        Color c = healthyWeedColor;
                        
                        // Add to appropriate list
                        if (stage == 1)
                        {
                            scratchMatrices1.Add(mat);
                            scratchColors1.Add(c);
                        }
                        else if (stage == 2)
                        {
                            scratchMatrices2.Add(mat);
                            scratchColors2.Add(c);
                        }
                        else
                        {
                            scratchMatrices3.Add(mat);
                            scratchColors3.Add(c);
                        }
                    }
                }
            }

            // Rebuild GPU arrays
            RebuildBatches(scratchMatrices1, scratchColors1, ref batchesStage1, ref colorsStage1);
            RebuildBatches(scratchMatrices2, scratchColors2, ref batchesStage2, ref colorsStage2);
            RebuildBatches(scratchMatrices3, scratchColors3, ref batchesStage3, ref colorsStage3);
        }

        private void RebuildBatches(List<Matrix4x4> matrices, List<Vector4> colors, ref List<Matrix4x4[]> batchMatrices, ref List<Vector4[]> batchColors)
        {
            // Clear current
            batchMatrices.Clear();
            batchColors.Clear();

            int total = matrices.Count;
            int pointer = 0;

            while (pointer < total)
            {
                int count = Mathf.Min(maxInstancesPerBatch, total - pointer);
                
                Matrix4x4[] matArray = new Matrix4x4[count];
                Vector4[] colArray = new Vector4[count];

                matrices.CopyTo(pointer, matArray, 0, count);
                colors.CopyTo(pointer, colArray, 0, count);

                batchMatrices.Add(matArray);
                batchColors.Add(colArray);

                pointer += count;
            }
        }

        private void RenderBatches()
        {
            RenderStage(weedMeshStage1, batchesStage1, colorsStage1);
            RenderStage(weedMeshStage2, batchesStage2, colorsStage2);
            RenderStage(weedMeshStage3, batchesStage3, colorsStage3);
        }

        private void RenderStage(Mesh mesh, List<Matrix4x4[]> matrices, List<Vector4[]> colors)
        {
            if (mesh == null || matrices.Count == 0) return;

            for (int i = 0; i < matrices.Count; i++)
            {
                propertyBlock.SetVectorArray("_Color", colors[i]);
                Graphics.DrawMeshInstanced(
                    mesh, 
                    0, 
                    weedMaterial, 
                    matrices[i], 
                    matrices[i].Length, 
                    propertyBlock, 
                    UnityEngine.Rendering.ShadowCastingMode.On, 
                    true
                );
            }
        }

        /// <summary>
        /// Generates a simple procedural mesh for weeds (intersecting quads)
        /// </summary>
        private Mesh GenerateProceduralWeedMesh(float size, int leaves)
        {
            Mesh m = new Mesh();
            m.name = "ProceduralWeed";

            List<Vector3> verts = new List<Vector3>();
            List<int> tris = new List<int>();
            List<Vector2> uvs = new List<Vector2>();

            for (int i = 0; i < leaves; i++)
            {
                float angle = (360f / leaves) * i;
                Quaternion q = Quaternion.Euler(0, angle, 0);

                // A simple quad blade slanted out
                // Base
                Vector3 p0 = Vector3.zero;
                // Tip
                Vector3 p1 = q * (new Vector3(0, size * 0.5f, size)); // Out and up
                // Width points
                Vector3 p2 = q * (new Vector3(-size * 0.2f, size * 0.2f, size * 0.2f));
                Vector3 p3 = q * (new Vector3(size * 0.2f, size * 0.2f, size * 0.2f));

                // Triangle
                int baseIdx = verts.Count;
                verts.Add(p0); // Base
                verts.Add(p2); // Left
                verts.Add(p1); // Tip
                verts.Add(p3); // Right

                tris.Add(baseIdx);
                tris.Add(baseIdx + 1);
                tris.Add(baseIdx + 2);

                tris.Add(baseIdx);
                tris.Add(baseIdx + 2);
                tris.Add(baseIdx + 3);
                
                // Double sided
                tris.Add(baseIdx);
                tris.Add(baseIdx + 2);
                tris.Add(baseIdx + 1);

                tris.Add(baseIdx);
                tris.Add(baseIdx + 3);
                tris.Add(baseIdx + 2);

                uvs.Add(new Vector2(0.5f, 0));
                uvs.Add(new Vector2(0, 0.5f));
                uvs.Add(new Vector2(0.5f, 1));
                uvs.Add(new Vector2(1, 0.5f));
            }

            m.SetVertices(verts);
            m.SetTriangles(tris, 0);
            m.SetUVs(0, uvs);
            m.RecalculateNormals();
            
            return m;
        }
    }
}
