using UnityEngine;
using System.Collections;
using System.Collections.Generic;

/// <summary>
/// Manages the player's tool inventory, selection, and usage.
/// Integrates with the lawn tile system to apply tool effects.
/// </summary>
public class ToolSystem : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform toolHolder; // Where tool models attach
    [SerializeField] private FirstPersonController playerController;
    [SerializeField] private AudioSource audioSource;
    
    [Header("Tool Inventory")]
    [SerializeField] private List<ToolData> availableTools = new List<ToolData>();
    [SerializeField] private int startingToolIndex = 0;
    
    [Header("Visual Feedback")]
    [SerializeField] private GameObject targetIndicatorPrefab;
    [SerializeField] private Color validTargetColor = Color.green;
    [SerializeField] private Color invalidTargetColor = Color.red;
    
    // Current state
    private ToolData currentTool;
    private int currentToolIndex = 0;
    private GameObject currentToolModel;
    private GameObject targetIndicator;
    private bool isUsingTool = false;
    private float cooldownTimer = 0f;
    
    // Cached references
    private LawnTileInteractive currentTargetTile;
    
    // Events
    public System.Action<ToolData> OnToolChanged;
    public System.Action<ToolData, LawnTileInteractive> OnToolUsed;
    public System.Action<float> OnToolProgress; // 0-1 progress during use
    
    private void Awake()
    {
        if (audioSource == null)
        {
            audioSource = GetComponent<AudioSource>();
            if (audioSource == null)
            {
                audioSource = gameObject.AddComponent<AudioSource>();
            }
        }
        
        // Create target indicator
        if (targetIndicatorPrefab != null)
        {
            targetIndicator = Instantiate(targetIndicatorPrefab);
            targetIndicator.SetActive(false);
        }
    }
    
    private void Start()
    {
        // Equip starting tool
        if (availableTools.Count > 0)
        {
            currentToolIndex = Mathf.Clamp(startingToolIndex, 0, availableTools.Count - 1);
            EquipTool(availableTools[currentToolIndex]);
        }
    }
    
    private void Update()
    {
        // Update cooldown
        if (cooldownTimer > 0)
        {
            cooldownTimer -= Time.deltaTime;
        }
        
        // Handle input
        HandleToolSwitching();
        UpdateTargetIndicator();
        HandleToolUse();
    }
    
    private void HandleToolSwitching()
    {
        if (isUsingTool) return;
        
        // Mouse scroll wheel (desktop)
        float scroll = Input.GetAxis("Mouse ScrollWheel");
        if (scroll > 0.1f)
        {
            CycleToNextTool();
        }
        else if (scroll < -0.1f)
        {
            CycleToPreviousTool();
        }
        
        // Number keys 1-9 for direct selection
        for (int i = 0; i < 9 && i < availableTools.Count; i++)
        {
            if (Input.GetKeyDown(KeyCode.Alpha1 + i))
            {
                SelectTool(i);
            }
        }
    }
    
    private void UpdateTargetIndicator()
    {
        if (currentTool == null || targetIndicator == null) return;
        
        if (playerController.GetLookPoint(out Vector3 point, out GameObject hitObject, currentTool.range))
        {
            // Check if we hit a lawn tile
            LawnTileInteractive tile = hitObject?.GetComponent<LawnTileInteractive>();
            if (tile == null)
            {
                tile = hitObject?.GetComponentInParent<LawnTileInteractive>();
            }
            
            currentTargetTile = tile;
            
            // Position and color indicator
            targetIndicator.SetActive(true);
            targetIndicator.transform.position = point + Vector3.up * 0.01f;
            
            // Size based on area of effect
            float indicatorSize = currentTool.areaOfEffect > 0 ? currentTool.areaOfEffect * 2f : 1f;
            targetIndicator.transform.localScale = Vector3.one * indicatorSize;
            
            // Color based on validity
            bool isValidTarget = IsValidTarget(tile);
            SetIndicatorColor(isValidTarget ? validTargetColor : invalidTargetColor);
        }
        else
        {
            targetIndicator.SetActive(false);
            currentTargetTile = null;
        }
    }
    
    private void HandleToolUse()
    {
        if (currentTool == null || isUsingTool) return;
        
        // Check for use input (left click or tap)
        bool usePressed = Input.GetMouseButtonDown(0) || 
                          (Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Began);
        
        // Check for hold input (for continuous tools like mower)
        bool useHeld = Input.GetMouseButton(0) ||
                       (Input.touchCount > 0);
        
        if (usePressed && cooldownTimer <= 0 && currentTargetTile != null)
        {
            if (IsValidTarget(currentTargetTile))
            {
                StartCoroutine(UseToolCoroutine());
            }
        }
    }
    
    private IEnumerator UseToolCoroutine()
    {
        isUsingTool = true;
        
        // Play start sound
        if (currentTool.startSound != null)
        {
            audioSource.PlayOneShot(currentTool.startSound);
        }
        
        // Use duration with progress updates
        float elapsed = 0f;
        while (elapsed < currentTool.useDuration)
        {
            elapsed += Time.deltaTime;
            float progress = elapsed / currentTool.useDuration;
            OnToolProgress?.Invoke(progress);
            
            // Play use sound partway through
            if (progress > 0.3f && progress < 0.35f && currentTool.useSound != null)
            {
                audioSource.PlayOneShot(currentTool.useSound);
            }
            
            yield return null;
        }
        
        // Apply tool effect
        ApplyToolEffect(currentTargetTile);
        
        // Play stop sound
        if (currentTool.stopSound != null)
        {
            audioSource.PlayOneShot(currentTool.stopSound);
        }
        
        // Notify listeners
        OnToolUsed?.Invoke(currentTool, currentTargetTile);
        
        // Start cooldown
        cooldownTimer = currentTool.cooldown;
        
        isUsingTool = false;
        OnToolProgress?.Invoke(0f);
    }
    
    /// <summary>
    /// Apply the current tool's effect to a lawn tile.
    /// This is where the scientific lawn mechanics integrate.
    /// </summary>
    private void ApplyToolEffect(LawnTileInteractive tile)
    {
        if (tile == null || currentTool == null) return;
        
        switch (currentTool.toolType)
        {
            case ToolType.Mower:
                tile.Mow(currentTool.cuttingHeightMM);
                break;
                
            case ToolType.Spreader:
                tile.ApplyProduct(currentTool.productType, currentTool.applicationRate);
                break;
                
            case ToolType.Sprayer:
                tile.ApplyProduct(currentTool.productType, currentTool.applicationRate);
                break;
                
            case ToolType.Aerator:
                tile.Aerate();
                break;
                
            case ToolType.Dethatcher:
                tile.Dethatch();
                break;
                
            case ToolType.Soil_Probe:
                tile.ProbeSoil();
                break;
                
            case ToolType.Thermometer:
                tile.MeasureSoilTemperature();
                break;
        }
        
        // Apply to nearby tiles if area of effect
        if (currentTool.areaOfEffect > 0)
        {
            ApplyAreaEffect(tile.transform.position);
        }
    }
    
    private void ApplyAreaEffect(Vector3 center)
    {
        Collider[] hits = Physics.OverlapSphere(center, currentTool.areaOfEffect);
        
        foreach (Collider hit in hits)
        {
            LawnTileInteractive tile = hit.GetComponent<LawnTileInteractive>();
            if (tile != null && tile != currentTargetTile)
            {
                ApplyToolEffect(tile);
            }
        }
    }
    
    private bool IsValidTarget(LawnTileInteractive tile)
    {
        if (tile == null) return false;
        
        switch (currentTool.toolType)
        {
            case ToolType.Mower:
                // Can only mow if grass is taller than cutting height
                return tile.GetGrassHeightMM() > currentTool.cuttingHeightMM;
                
            case ToolType.Spreader:
            case ToolType.Sprayer:
                // Check if product application makes sense
                return CanApplyProduct(tile, currentTool.productType);
                
            default:
                return true;
        }
    }
    
    private bool CanApplyProduct(LawnTileInteractive tile, ProductType product)
    {
        // Scientific accuracy: preemergent timing based on soil temperature
        if (product == ProductType.Preemergent_Crabgrass)
        {
            float soilTempF = tile.GetSoilTemperatureFahrenheit();
            // Optimal window: 50-55°F. After 55°F, crabgrass starts germinating
            if (soilTempF > 60f)
            {
                // Too late - crabgrass already germinating
                return false;
            }
        }
        
        return true;
    }
    
    private void SetIndicatorColor(Color color)
    {
        if (targetIndicator == null) return;
        
        Renderer renderer = targetIndicator.GetComponent<Renderer>();
        if (renderer != null)
        {
            renderer.material.color = color;
        }
    }
    
    // Public methods for tool management
    
    public void SelectTool(int index)
    {
        if (index < 0 || index >= availableTools.Count) return;
        if (isUsingTool) return;
        
        currentToolIndex = index;
        EquipTool(availableTools[index]);
    }
    
    public void CycleToNextTool()
    {
        if (availableTools.Count == 0) return;
        
        int nextIndex = (currentToolIndex + 1) % availableTools.Count;
        SelectTool(nextIndex);
    }
    
    public void CycleToPreviousTool()
    {
        if (availableTools.Count == 0) return;
        
        int prevIndex = (currentToolIndex - 1 + availableTools.Count) % availableTools.Count;
        SelectTool(prevIndex);
    }
    
    private void EquipTool(ToolData tool)
    {
        // Remove old model
        if (currentToolModel != null)
        {
            Destroy(currentToolModel);
        }
        
        currentTool = tool;
        
        // Spawn new model
        if (tool.modelPrefab != null && toolHolder != null)
        {
            currentToolModel = Instantiate(tool.modelPrefab, toolHolder);
            currentToolModel.transform.localPosition = Vector3.zero;
            currentToolModel.transform.localRotation = Quaternion.identity;
        }
        
        OnToolChanged?.Invoke(tool);
    }
    
    public void AddTool(ToolData tool)
    {
        if (!availableTools.Contains(tool))
        {
            availableTools.Add(tool);
        }
    }
    
    public void RemoveTool(ToolData tool)
    {
        availableTools.Remove(tool);
        
        if (currentTool == tool)
        {
            SelectTool(0);
        }
    }
    
    // Getters
    public ToolData GetCurrentTool() => currentTool;
    public List<ToolData> GetAvailableTools() => availableTools;
    public bool IsToolInUse() => isUsingTool;
    public float GetCooldownRemaining() => cooldownTimer;
}
