using UnityEngine;

/// <summary>
/// Handles player interaction with lawn tiles via raycasting.
/// Works with FirstPersonController to determine what the player is looking at.
/// Provides hover and selection feedback.
/// </summary>
public class PlayerInteraction : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private FirstPersonController playerController;
    [SerializeField] private ToolSystem toolSystem;
    [SerializeField] private GameHUD gameHUD;
    
    [Header("Interaction Settings")]
    [SerializeField] private float interactionRange = 5f;
    [SerializeField] private LayerMask interactableLayers;
    [SerializeField] private float hoverUpdateInterval = 0.1f;  // Don't raycast every frame
    
    [Header("Visual Feedback")]
    [SerializeField] private Material highlightMaterial;
    [SerializeField] private Color hoverColor = new Color(1f, 1f, 0.5f, 0.3f);
    [SerializeField] private Color selectedColor = new Color(0.5f, 1f, 0.5f, 0.5f);
    
    // State
    private LawnTileInteractive currentHoverTile;
    private LawnTileInteractive selectedTile;
    private float hoverTimer;
    
    // Original materials for restoration
    private Material[] originalMaterials;
    private Renderer hoveredRenderer;
    
    private void Awake()
    {
        // Auto-find references
        if (playerController == null)
        {
            playerController = FindObjectOfType<FirstPersonController>();
        }
        
        if (toolSystem == null)
        {
            toolSystem = FindObjectOfType<ToolSystem>();
        }
        
        if (gameHUD == null)
        {
            gameHUD = FindObjectOfType<GameHUD>();
        }
    }
    
    private void Update()
    {
        // Throttle hover updates for performance
        hoverTimer += Time.deltaTime;
        if (hoverTimer >= hoverUpdateInterval)
        {
            hoverTimer = 0f;
            UpdateHover();
        }
        
        HandleInput();
    }
    
    private void UpdateHover()
    {
        LawnTileInteractive newHoverTile = null;
        
        if (playerController != null && 
            playerController.GetLookPoint(out Vector3 point, out GameObject hitObject, interactionRange))
        {
            // Try to get lawn tile from hit object
            newHoverTile = hitObject.GetComponent<LawnTileInteractive>();
            if (newHoverTile == null)
            {
                newHoverTile = hitObject.GetComponentInParent<LawnTileInteractive>();
            }
        }
        
        // Handle hover change
        if (newHoverTile != currentHoverTile)
        {
            // Clear old hover
            if (currentHoverTile != null && currentHoverTile != selectedTile)
            {
                ClearHighlight(currentHoverTile);
            }
            
            // Apply new hover
            if (newHoverTile != null && newHoverTile != selectedTile)
            {
                ApplyHighlight(newHoverTile, hoverColor);
            }
            
            currentHoverTile = newHoverTile;
            
            // Update HUD with hover info
            if (currentHoverTile != null)
            {
                gameHUD?.ShowTileInfo(currentHoverTile);
            }
            else if (selectedTile == null)
            {
                gameHUD?.HideTileInfo();
            }
        }
    }
    
    private void HandleInput()
    {
        // Right-click or long press to select/inspect
        bool selectInput = Input.GetMouseButtonDown(1);
        
        // Check for long press on mobile
        if (Input.touchCount > 0)
        {
            Touch touch = Input.GetTouch(0);
            if (touch.phase == TouchPhase.Stationary && touch.position.x > Screen.width * 0.5f)
            {
                // Long press on right side
                selectInput = true;
            }
        }
        
        if (selectInput)
        {
            if (currentHoverTile != null)
            {
                SelectTile(currentHoverTile);
            }
            else
            {
                DeselectTile();
            }
        }
        
        // Escape to deselect
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            DeselectTile();
        }
        
        // E key to inspect selected tile
        if (Input.GetKeyDown(KeyCode.E) && selectedTile != null)
        {
            InspectTile(selectedTile);
        }
        
        // Q key to quick measure soil temperature (useful for preemergent timing)
        if (Input.GetKeyDown(KeyCode.Q))
        {
            if (currentHoverTile != null)
            {
                currentHoverTile.MeasureSoilTemperature();
            }
        }
    }
    
    private void SelectTile(LawnTileInteractive tile)
    {
        // Clear previous selection
        if (selectedTile != null && selectedTile != tile)
        {
            ClearHighlight(selectedTile);
        }
        
        selectedTile = tile;
        ApplyHighlight(tile, selectedColor);
        
        gameHUD?.ShowTileInfo(tile);
    }
    
    private void DeselectTile()
    {
        if (selectedTile != null)
        {
            ClearHighlight(selectedTile);
            selectedTile = null;
        }
        
        gameHUD?.HideTileInfo();
    }
    
    private void InspectTile(LawnTileInteractive tile)
    {
        // Use soil probe on selected tile
        tile.ProbeSoil();
    }
    
    private void ApplyHighlight(LawnTileInteractive tile, Color color)
    {
        Renderer renderer = tile.GetComponentInChildren<Renderer>();
        if (renderer == null) return;
        
        // Store original if this is a new renderer
        if (renderer != hoveredRenderer)
        {
            if (hoveredRenderer != null)
            {
                RestoreOriginalMaterials();
            }
            
            hoveredRenderer = renderer;
            originalMaterials = renderer.materials;
        }
        
        // Apply highlight
        if (highlightMaterial != null)
        {
            // Add highlight material as overlay
            Material[] newMats = new Material[originalMaterials.Length + 1];
            originalMaterials.CopyTo(newMats, 0);
            
            Material highlightInstance = new Material(highlightMaterial);
            highlightInstance.color = color;
            newMats[newMats.Length - 1] = highlightInstance;
            
            renderer.materials = newMats;
        }
        else
        {
            // Fallback: tint existing materials
            foreach (Material mat in renderer.materials)
            {
                mat.SetColor("_EmissionColor", color * 0.3f);
                mat.EnableKeyword("_EMISSION");
            }
        }
    }
    
    private void ClearHighlight(LawnTileInteractive tile)
    {
        Renderer renderer = tile.GetComponentInChildren<Renderer>();
        if (renderer == null) return;
        
        if (renderer == hoveredRenderer && originalMaterials != null)
        {
            RestoreOriginalMaterials();
        }
        else
        {
            // Fallback: remove emission
            foreach (Material mat in renderer.materials)
            {
                mat.SetColor("_EmissionColor", Color.black);
                mat.DisableKeyword("_EMISSION");
            }
        }
    }
    
    private void RestoreOriginalMaterials()
    {
        if (hoveredRenderer != null && originalMaterials != null)
        {
            hoveredRenderer.materials = originalMaterials;
        }
        
        hoveredRenderer = null;
        originalMaterials = null;
    }
    
    // ==================== PUBLIC API ====================
    
    public LawnTileInteractive GetHoveredTile() => currentHoverTile;
    public LawnTileInteractive GetSelectedTile() => selectedTile;
    
    /// <summary>
    /// Get all tiles within radius of a point.
    /// Useful for area-of-effect tools.
    /// </summary>
    public LawnTileInteractive[] GetTilesInRadius(Vector3 center, float radius)
    {
        Collider[] hits = Physics.OverlapSphere(center, radius, interactableLayers);
        
        System.Collections.Generic.List<LawnTileInteractive> tiles = 
            new System.Collections.Generic.List<LawnTileInteractive>();
        
        foreach (Collider col in hits)
        {
            LawnTileInteractive tile = col.GetComponent<LawnTileInteractive>();
            if (tile == null)
            {
                tile = col.GetComponentInParent<LawnTileInteractive>();
            }
            
            if (tile != null && !tiles.Contains(tile))
            {
                tiles.Add(tile);
            }
        }
        
        return tiles.ToArray();
    }
}
