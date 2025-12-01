using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;
using LawnCareSimulator.Core;
using LawnCareSimulator.Simulation;

/// <summary>
/// Manages the in-game HUD displaying tool info, lawn status,
/// time/date, and contextual information panels.
/// Designed for mobile-friendly UI.
/// </summary>
public class GameHUD : MonoBehaviour
{
    [Header("Tool Display")]
    [SerializeField] private Image currentToolIcon;
    [SerializeField] private TextMeshProUGUI currentToolName;
    [SerializeField] private Image cooldownOverlay;
    [SerializeField] private Image useProgressBar;
    [SerializeField] private Transform toolbarContainer;
    [SerializeField] private GameObject toolSlotPrefab;
    
    [Header("Time Display")]
    [SerializeField] private TextMeshProUGUI timeText;
    [SerializeField] private TextMeshProUGUI dateText;
    [SerializeField] private TextMeshProUGUI seasonText;
    [SerializeField] private Image timeOfDayIcon;
    [SerializeField] private Sprite[] timeIcons; // Morning, Noon, Evening, Night
    
    [Header("Weather Display")]
    [SerializeField] private Image weatherIcon;
    [SerializeField] private TextMeshProUGUI temperatureText;
    [SerializeField] private TextMeshProUGUI soilTempText;
    [SerializeField] private Sprite[] weatherIcons; // Sunny, Cloudy, Rainy, etc.
    
    [Header("Tile Info Panel")]
    [SerializeField] private GameObject tileInfoPanel;
    [SerializeField] private TextMeshProUGUI tilePositionText;
    [SerializeField] private TextMeshProUGUI grassHeightText;
    [SerializeField] private TextMeshProUGUI grassHealthText;
    [SerializeField] private Slider grassHealthSlider;
    [SerializeField] private TextMeshProUGUI weedStatusText;
    [SerializeField] private Image preemergentIndicator;
    
    [Header("Alert System")]
    [SerializeField] private GameObject alertPanel;
    [SerializeField] private TextMeshProUGUI alertText;
    [SerializeField] private Image alertIcon;
    [SerializeField] private float alertDuration = 3f;
    
    [Header("Detailed Info Panel (Soil Probe)")]
    [SerializeField] private GameObject detailPanel;
    [SerializeField] private TextMeshProUGUI detailText;
    [SerializeField] private Button closeDetailButton;
    
    [Header("Mobile Controls")]
    [SerializeField] private GameObject mobileControlsPanel;
    [SerializeField] private Button prevToolButton;
    [SerializeField] private Button nextToolButton;
    [SerializeField] private Button useToolButton;
    
    [Header("Preemergent Warning")]
    [SerializeField] private GameObject preemergentWarningPanel;
    [SerializeField] private TextMeshProUGUI preemergentWarningText;
    [SerializeField] private Slider soilTempSlider;
    
    // References
    private ToolSystem toolSystem;
    private TimeSystem timeSystem;
    private WeatherSystem weatherSystem;
    private LawnTileInteractive currentTargetTile;
    
    // State
    private Coroutine alertCoroutine;
    private bool isMobile;
    
    private void Awake()
    {
        isMobile = Application.platform == RuntimePlatform.Android ||
                   Application.platform == RuntimePlatform.IPhonePlayer;
        
        // Show/hide mobile controls
        if (mobileControlsPanel != null)
        {
            mobileControlsPanel.SetActive(isMobile);
        }
    }
    
    private void Start()
    {
        // Find systems
        toolSystem = FindObjectOfType<ToolSystem>();
        timeSystem = FindObjectOfType<TimeSystem>();
        weatherSystem = FindObjectOfType<WeatherSystem>();
        
        // Subscribe to events
        if (toolSystem != null)
        {
            toolSystem.OnToolChanged += HandleToolChanged;
            toolSystem.OnToolUsed += HandleToolUsed;
            toolSystem.OnToolProgress += HandleToolProgress;
        }
        
        // Setup buttons
        if (closeDetailButton != null)
        {
            closeDetailButton.onClick.AddListener(CloseDetailPanel);
        }
        
        SetupMobileButtons();
        
        // Initialize panels
        if (tileInfoPanel != null) tileInfoPanel.SetActive(false);
        if (alertPanel != null) alertPanel.SetActive(false);
        if (detailPanel != null) detailPanel.SetActive(false);
        
        // Build toolbar
        BuildToolbar();
    }
    
    private void Update()
    {
        UpdateTimeDisplay();
        UpdateWeatherDisplay();
        UpdateCooldownDisplay();
        CheckPreemergentWindow();
    }
    
    private void SetupMobileButtons()
    {
        if (prevToolButton != null)
        {
            prevToolButton.onClick.AddListener(() => toolSystem?.CycleToPreviousTool());
        }
        
        if (nextToolButton != null)
        {
            nextToolButton.onClick.AddListener(() => toolSystem?.CycleToNextTool());
        }
    }
    
    private void BuildToolbar()
    {
        if (toolSystem == null || toolbarContainer == null || toolSlotPrefab == null) return;
        
        // Clear existing
        foreach (Transform child in toolbarContainer)
        {
            Destroy(child.gameObject);
        }
        
        // Create slot for each tool
        var tools = toolSystem.GetAvailableTools();
        for (int i = 0; i < tools.Count; i++)
        {
            int index = i; // Capture for closure
            GameObject slot = Instantiate(toolSlotPrefab, toolbarContainer);
            
            Image icon = slot.GetComponentInChildren<Image>();
            if (icon != null && tools[i].icon != null)
            {
                icon.sprite = tools[i].icon;
            }
            
            // Add number label
            TextMeshProUGUI label = slot.GetComponentInChildren<TextMeshProUGUI>();
            if (label != null)
            {
                label.text = (i + 1).ToString();
            }
            
            // Make clickable
            Button button = slot.GetComponent<Button>();
            if (button != null)
            {
                button.onClick.AddListener(() => toolSystem.SelectTool(index));
            }
        }
    }
    
    // ==================== EVENT HANDLERS ====================
    
    private void HandleToolChanged(ToolData tool)
    {
        if (currentToolIcon != null && tool.icon != null)
        {
            currentToolIcon.sprite = tool.icon;
        }
        
        if (currentToolName != null)
        {
            currentToolName.text = tool.toolName;
        }
        
        // Highlight in toolbar
        UpdateToolbarSelection();
    }
    
    private void HandleToolUsed(ToolData tool, LawnTileInteractive tile)
    {
        // Show brief feedback
        string message = GetToolUseMessage(tool, tile);
        ShowAlert(message, AlertType.Info);
    }
    
    private void HandleToolProgress(float progress)
    {
        if (useProgressBar != null)
        {
            useProgressBar.fillAmount = progress;
        }
    }
    
    // ==================== DISPLAY UPDATES ====================
    
    private void UpdateTimeDisplay()
    {
        if (timeSystem == null) return;
        
        if (timeText != null)
        {
            timeText.text = timeSystem.CurrentDate.ToString();
        }
        
        if (dateText != null)
        {
            dateText.text = timeSystem.CurrentDate.ToLongString();
        }
        
        if (seasonText != null)
        {
            seasonText.text = timeSystem.GetCurrentSeason().ToString();
        }
        
        // Time of day icon
        if (timeOfDayIcon != null && timeIcons != null && timeIcons.Length >= 4)
        {
            float hours = timeSystem.GetTimeOfDayHours();
            int iconIndex = 0;
            
            if (hours >= 6 && hours < 12) iconIndex = 0;       // Morning
            else if (hours >= 12 && hours < 17) iconIndex = 1; // Afternoon
            else if (hours >= 17 && hours < 20) iconIndex = 2; // Evening
            else iconIndex = 3;                               // Night
            
            timeOfDayIcon.sprite = timeIcons[iconIndex];
        }
    }
    
    private void UpdateWeatherDisplay()
    {
        if (weatherSystem == null) return;
        
        if (temperatureText != null)
        {
            // Convert C to F for display
            float tempC = weatherSystem.GetCurrentTemperature();
            float tempF = (tempC * 9f / 5f) + 32f;
            temperatureText.text = $"{tempF:F0}°F";
        }
    }
    
    private void UpdateCooldownDisplay()
    {
        if (toolSystem == null || cooldownOverlay == null) return;
        
        float remaining = toolSystem.GetCooldownRemaining();
        ToolData currentTool = toolSystem.GetCurrentTool();
        
        if (currentTool != null && currentTool.cooldown > 0)
        {
            cooldownOverlay.fillAmount = remaining / currentTool.cooldown;
        }
        else
        {
            cooldownOverlay.fillAmount = 0;
        }
    }
    
    private void UpdateToolbarSelection()
    {
        if (toolbarContainer == null || toolSystem == null) return;
        
        var tools = toolSystem.GetAvailableTools();
        var currentTool = toolSystem.GetCurrentTool();
        
        int i = 0;
        foreach (Transform slot in toolbarContainer)
        {
            Image bg = slot.GetComponent<Image>();
            if (bg != null)
            {
                bool isSelected = (i < tools.Count && tools[i] == currentTool);
                bg.color = isSelected ? Color.yellow : Color.white;
            }
            i++;
        }
    }
    
    private void CheckPreemergentWindow()
    {
        if (preemergentWarningPanel == null || weatherSystem == null) return;
        
        float avgSoilTemp = weatherSystem.GetSoilTemperatureFahrenheit();
        
        // Show warning when in preemergent window (50-60°F)
        bool showWarning = avgSoilTemp >= 48f && avgSoilTemp <= 62f;
        preemergentWarningPanel.SetActive(showWarning);
        
        if (showWarning)
        {
            if (preemergentWarningText != null)
            {
                if (avgSoilTemp < 50f)
                {
                    preemergentWarningText.text = "Soil warming up. Preemergent window approaching.";
                }
                else if (avgSoilTemp < 55f)
                {
                    preemergentWarningText.text = "★ OPTIMAL TIME for preemergent! ★";
                }
                else if (avgSoilTemp < 60f)
                {
                    preemergentWarningText.text = "⚠ APPLY NOW! Crabgrass germination imminent!";
                }
                else
                {
                    preemergentWarningText.text = "❌ Late for preemergent. Watch for crabgrass.";
                }
            }
            
            if (soilTempSlider != null)
            {
                // Slider shows 48-62 range, optimal is 50-55
                soilTempSlider.value = Mathf.InverseLerp(48f, 62f, avgSoilTemp);
            }
        }
    }
    
    // ==================== TILE INFO ====================
    
    /// <summary>
    /// Show info panel for the targeted lawn tile.
    /// Called by player interaction system.
    /// </summary>
    public void ShowTileInfo(LawnTileInteractive tile)
    {
        if (tileInfoPanel == null || tile == null) return;
        
        currentTargetTile = tile;
        tileInfoPanel.SetActive(true);
        
        // Unsubscribe from previous
        if (currentTargetTile != null)
        {
            currentTargetTile.OnTileInfoRequested -= HandleTileInfoRequested;
        }
        
        // Subscribe to new
        tile.OnTileInfoRequested += HandleTileInfoRequested;
        
        UpdateTileInfoDisplay(tile);
    }
    
    public void HideTileInfo()
    {
        if (tileInfoPanel != null)
        {
            tileInfoPanel.SetActive(false);
        }
        
        if (currentTargetTile != null)
        {
            currentTargetTile.OnTileInfoRequested -= HandleTileInfoRequested;
            currentTargetTile = null;
        }
    }
    
    private void UpdateTileInfoDisplay(LawnTileInteractive tile)
    {
        if (tilePositionText != null)
        {
            Vector2Int pos = tile.GetGridPosition();
            tilePositionText.text = $"Tile [{pos.x}, {pos.y}]";
        }
        
        if (grassHeightText != null)
        {
            int heightMM = tile.GetGrassHeightMM();
            float heightInches = heightMM / 25.4f;
            grassHeightText.text = $"Height: {heightMM}mm ({heightInches:F1}\")";
        }
        
        if (grassHealthText != null)
        {
            float health = tile.GetGrassHealth();
            grassHealthText.text = $"Health: {health:F0}%";
        }
        
        if (grassHealthSlider != null)
        {
            grassHealthSlider.value = tile.GetGrassHealth() / 100f;
        }
        
        if (weedStatusText != null)
        {
            float weedPressure = tile.GetCrabgrassPressure();
            WeedLifecycle stage = tile.GetCrabgrassStage();
            
            if (weedPressure <= 0)
            {
                weedStatusText.text = "Weeds: None";
                weedStatusText.color = Color.green;
            }
            else
            {
                weedStatusText.text = $"Crabgrass: {weedPressure:F0}% ({stage})";
                weedStatusText.color = weedPressure > 50 ? Color.red : Color.yellow;
            }
        }
        
        if (preemergentIndicator != null)
        {
            preemergentIndicator.color = tile.HasPreemergentBarrier() ? Color.blue : Color.gray;
        }
    }
    
    private void HandleTileInfoRequested(LawnTileInteractive tile, string info)
    {
        ShowDetailPanel(info);
    }
    
    // ==================== DETAIL PANEL ====================
    
    public void ShowDetailPanel(string info)
    {
        if (detailPanel == null) return;
        
        detailPanel.SetActive(true);
        
        if (detailText != null)
        {
            detailText.text = info;
        }
    }
    
    public void CloseDetailPanel()
    {
        if (detailPanel != null)
        {
            detailPanel.SetActive(false);
        }
    }
    
    // ==================== ALERTS ====================
    
    public enum AlertType { Info, Warning, Error, Success }
    
    public void ShowAlert(string message, AlertType type = AlertType.Info)
    {
        if (alertPanel == null) return;
        
        if (alertCoroutine != null)
        {
            StopCoroutine(alertCoroutine);
        }
        
        alertPanel.SetActive(true);
        
        if (alertText != null)
        {
            alertText.text = message;
        }
        
        // Color by type
        Color alertColor = type switch
        {
            AlertType.Warning => new Color(1f, 0.8f, 0.2f),
            AlertType.Error => new Color(1f, 0.3f, 0.3f),
            AlertType.Success => new Color(0.3f, 1f, 0.3f),
            _ => Color.white
        };
        
        if (alertText != null) alertText.color = alertColor;
        
        alertCoroutine = StartCoroutine(HideAlertAfterDelay());
    }
    
    private IEnumerator HideAlertAfterDelay()
    {
        yield return new WaitForSeconds(alertDuration);
        
        if (alertPanel != null)
        {
            alertPanel.SetActive(false);
        }
    }
    
    private string GetToolUseMessage(ToolData tool, LawnTileInteractive tile)
    {
        Vector2Int pos = tile.GetGridPosition();
        
        return tool.toolType switch
        {
            ToolType.Mower => $"Mowed tile [{pos.x},{pos.y}] to {tool.cuttingHeightMM}mm",
            ToolType.Spreader => $"Applied {tool.productType} to tile [{pos.x},{pos.y}]",
            ToolType.Sprayer => $"Sprayed {tool.productType} on tile [{pos.x},{pos.y}]",
            ToolType.Aerator => $"Aerated tile [{pos.x},{pos.y}]",
            ToolType.Dethatcher => $"Dethatched tile [{pos.x},{pos.y}]",
            ToolType.Soil_Probe => $"Probed soil at [{pos.x},{pos.y}]",
            ToolType.Thermometer => $"Measured temperature at [{pos.x},{pos.y}]",
            _ => $"Used {tool.toolName}"
        };
    }
    
    private void OnDestroy()
    {
        if (toolSystem != null)
        {
            toolSystem.OnToolChanged -= HandleToolChanged;
            toolSystem.OnToolUsed -= HandleToolUsed;
            toolSystem.OnToolProgress -= HandleToolProgress;
        }
        
        if (currentTargetTile != null)
        {
            currentTargetTile.OnTileInfoRequested -= HandleTileInfoRequested;
        }
    }
}
