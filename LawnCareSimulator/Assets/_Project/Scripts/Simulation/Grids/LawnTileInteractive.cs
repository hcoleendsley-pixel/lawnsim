using UnityEngine;
using System;

/// <summary>
/// Interactive lawn tile component that bridges player actions with
/// the scientific simulation systems (grass growth, weeds, soil).
/// Attach to each tile in your 10x10 grid.
/// 
/// Uses millimeters for height (per project standard).
/// Uses 0-100 for health percentages (per project standard).
/// </summary>
public class LawnTileInteractive : MonoBehaviour
{
    [Header("Tile Identity")]
    [SerializeField] private int gridX;
    [SerializeField] private int gridY;
    
    [Header("Grass State - Kentucky Bluegrass")]
    [SerializeField] private int grassHeightMM = 75;      // Current height in millimeters
    [SerializeField] private float grassHealth = 100f;     // 0-100 percentage
    [SerializeField] private float grassDensity = 100f;    // 0-100 percentage
    [SerializeField] private PlantLifecycle grassLifecycle = PlantLifecycle.Mature;
    
    [Header("Soil Conditions")]
    [SerializeField] private float soilMoisturePercent = 50f;  // 0-100
    [SerializeField] private float soilTemperatureF = 55f;     // Fahrenheit (critical for preemergent timing)
    [SerializeField] private float soilCompaction = 0f;        // 0-100 (0 = loose, 100 = compacted)
    [SerializeField] private float soilPH = 6.5f;              // Ideal for KBG: 6.0-7.0
    [SerializeField] private float thatchDepthMM = 10f;        // Thatch layer thickness
    
    [Header("Nutrient Levels")]
    [SerializeField] private float nitrogenLevel = 50f;    // 0-100
    [SerializeField] private float phosphorusLevel = 50f;  // 0-100
    [SerializeField] private float potassiumLevel = 50f;   // 0-100
    
    [Header("Weed Pressure")]
    [SerializeField] private float crabgrassPressure = 0f;     // 0-100 (0 = none, 100 = overrun)
    [SerializeField] private WeedLifecycle crabgrassStage = WeedLifecycle.None;
    [SerializeField] private bool hasPreemergentBarrier = false;
    [SerializeField] private float preemergentStrength = 0f;   // Degrades over time
    
    [Header("Visual References")]
    [SerializeField] private Renderer grassRenderer;
    [SerializeField] private GameObject[] weedObjects;         // Enable based on weed pressure
    
    // Events for UI and feedback
    public event Action<LawnTileInteractive, string> OnTileInfoRequested;
    public event Action<LawnTileInteractive, float> OnSoilTemperatureRead;
    public event Action<LawnTileInteractive> OnTileStateChanged;
    
    // Constants based on Kentucky Bluegrass biology
    private const int MIN_HEALTHY_HEIGHT_MM = 63;   // 2.5 inches minimum
    private const int MAX_HEALTHY_HEIGHT_MM = 100;  // 4 inches maximum
    private const int IDEAL_HEIGHT_MM = 75;         // 3 inches ideal
    private const float CRABGRASS_GERMINATION_TEMP_F = 55f;  // Soil temp threshold
    
    private void Awake()
    {
        if (grassRenderer == null)
        {
            grassRenderer = GetComponentInChildren<Renderer>();
        }
    }
    
    /// <summary>
    /// Initialize tile position in grid
    /// </summary>
    public void Initialize(int x, int y)
    {
        gridX = x;
        gridY = y;
    }
    
    // ==================== TOOL ACTIONS ====================
    
    /// <summary>
    /// Mow the grass to the specified height.
    /// Scientific note: Never remove more than 1/3 of grass blade at once.
    /// </summary>
    public void Mow(int targetHeightMM)
    {
        if (grassHeightMM <= targetHeightMM) return;
        
        int heightRemoved = grassHeightMM - targetHeightMM;
        int maxRemoval = grassHeightMM / 3; // 1/3 rule
        
        // Apply stress if violating 1/3 rule
        if (heightRemoved > maxRemoval)
        {
            float stressAmount = (heightRemoved - maxRemoval) * 0.5f;
            ApplyStress(stressAmount);
            
            Debug.Log($"Tile [{gridX},{gridY}]: Scalped! Removed {heightRemoved}mm (max safe: {maxRemoval}mm). Stress applied.");
        }
        
        grassHeightMM = targetHeightMM;
        
        // Mowing stimulates tillering (side shoot growth) in healthy grass
        if (grassHealth > 70 && targetHeightMM >= MIN_HEALTHY_HEIGHT_MM)
        {
            grassDensity = Mathf.Min(100f, grassDensity + 0.5f);
        }
        
        UpdateVisuals();
        OnTileStateChanged?.Invoke(this);
    }
    
    /// <summary>
    /// Apply a lawn care product (fertilizer, herbicide, etc.)
    /// </summary>
    public void ApplyProduct(ProductType product, float applicationRate)
    {
        switch (product)
        {
            // Fertilizers
            case ProductType.Nitrogen_Quick:
                nitrogenLevel = Mathf.Min(100f, nitrogenLevel + applicationRate * 30f);
                // Quick release can burn if over-applied
                if (nitrogenLevel > 90f && soilMoisturePercent < 30f)
                {
                    ApplyStress(10f);
                    Debug.Log($"Tile [{gridX},{gridY}]: Fertilizer burn! Too much nitrogen with low moisture.");
                }
                break;
                
            case ProductType.Nitrogen_Slow:
                // Slow release is safer, adds over time (handled by simulation tick)
                nitrogenLevel = Mathf.Min(100f, nitrogenLevel + applicationRate * 15f);
                break;
                
            case ProductType.Balanced_Fertilizer:
                nitrogenLevel = Mathf.Min(100f, nitrogenLevel + applicationRate * 15f);
                phosphorusLevel = Mathf.Min(100f, phosphorusLevel + applicationRate * 10f);
                potassiumLevel = Mathf.Min(100f, potassiumLevel + applicationRate * 10f);
                break;
                
            // Preemergent Herbicide
            case ProductType.Preemergent_Crabgrass:
                ApplyPreemergent(applicationRate);
                break;
                
            // Postemergent Herbicide
            case ProductType.Postemergent_Grassy:
                ApplyPostemergentGrassy(applicationRate);
                break;
                
            case ProductType.Postemergent_Broadleaf:
                // Would affect broadleaf weeds (not crabgrass)
                break;
                
            // Soil amendments
            case ProductType.Lime:
                soilPH = Mathf.Min(8f, soilPH + applicationRate * 0.2f);
                break;
                
            case ProductType.Sulfur:
                soilPH = Mathf.Max(4f, soilPH - applicationRate * 0.2f);
                break;
                
            // Seeding
            case ProductType.Seed_KentuckyBlue:
                if (grassDensity < 80f && soilMoisturePercent > 40f)
                {
                    // Seed needs good soil contact and moisture
                    grassDensity = Mathf.Min(100f, grassDensity + applicationRate * 10f);
                    grassLifecycle = PlantLifecycle.Seedling;
                }
                break;
        }
        
        UpdateVisuals();
        OnTileStateChanged?.Invoke(this);
    }
    
    /// <summary>
    /// Apply preemergent herbicide barrier.
    /// CRITICAL: Timing based on soil temperature!
    /// </summary>
    private void ApplyPreemergent(float rate)
    {
        // Scientific accuracy: preemergent must be applied BEFORE crabgrass germinates
        // Crabgrass germinates when soil temp at 2-inch depth reaches 55°F for 3+ days
        
        if (soilTemperatureF >= 60f && crabgrassStage != WeedLifecycle.None)
        {
            Debug.Log($"Tile [{gridX},{gridY}]: Preemergent applied too late! Crabgrass already germinating at {soilTemperatureF}°F.");
            // Preemergent won't help existing crabgrass
            return;
        }
        
        hasPreemergentBarrier = true;
        preemergentStrength = Mathf.Min(100f, rate * 50f);
        
        Debug.Log($"Tile [{gridX},{gridY}]: Preemergent barrier active. Soil temp: {soilTemperatureF}°F. Good timing!");
    }
    
    /// <summary>
    /// Apply postemergent herbicide to emerged crabgrass.
    /// Most effective on young crabgrass (2-4 tillers).
    /// </summary>
    private void ApplyPostemergentGrassy(float rate)
    {
        if (crabgrassStage == WeedLifecycle.None)
        {
            Debug.Log($"Tile [{gridX},{gridY}]: No crabgrass to treat.");
            return;
        }
        
        float effectiveness = 0f;
        
        switch (crabgrassStage)
        {
            case WeedLifecycle.Seedling:
                effectiveness = 0.9f; // 90% effective on seedlings
                break;
            case WeedLifecycle.Juvenile:
                effectiveness = 0.7f; // 70% effective on juveniles (2-4 tillers)
                break;
            case WeedLifecycle.Mature:
                effectiveness = 0.3f; // Only 30% effective on mature crabgrass
                Debug.Log($"Tile [{gridX},{gridY}]: Mature crabgrass is resistant! Consider multiple applications.");
                break;
            case WeedLifecycle.Seeding:
                effectiveness = 0.1f; // Too late - it's already seeding
                Debug.Log($"Tile [{gridX},{gridY}]: Crabgrass is seeding. Treatment won't prevent spread.");
                break;
        }
        
        crabgrassPressure = Mathf.Max(0f, crabgrassPressure - (rate * effectiveness * 30f));
        
        if (crabgrassPressure <= 0f)
        {
            crabgrassStage = WeedLifecycle.None;
        }
        
        // Postemergent can stress desirable grass slightly
        ApplyStress(rate * 2f);
    }
    
    /// <summary>
    /// Aerate the soil to reduce compaction.
    /// Best done in fall for cool-season grasses.
    /// </summary>
    public void Aerate()
    {
        soilCompaction = Mathf.Max(0f, soilCompaction - 30f);
        
        // Aeration improves root growth and water penetration
        grassHealth = Mathf.Min(100f, grassHealth + 5f);
        
        // Temporarily damages preemergent barrier
        if (hasPreemergentBarrier)
        {
            preemergentStrength *= 0.5f;
            Debug.Log($"Tile [{gridX},{gridY}]: Aeration broke preemergent barrier. Reapply if needed.");
        }
        
        OnTileStateChanged?.Invoke(this);
    }
    
    /// <summary>
    /// Remove thatch layer.
    /// Thatch > 0.5 inch (12.7mm) impedes water and nutrients.
    /// </summary>
    public void Dethatch()
    {
        thatchDepthMM = Mathf.Max(0f, thatchDepthMM - 10f);
        
        // Dethatching is stressful - only do when necessary
        ApplyStress(5f);
        
        // Also damages preemergent barrier
        if (hasPreemergentBarrier)
        {
            preemergentStrength *= 0.3f;
        }
        
        OnTileStateChanged?.Invoke(this);
    }
    
    /// <summary>
    /// Probe soil to get detailed information.
    /// </summary>
    public void ProbeSoil()
    {
        string info = $"=== Soil Probe Results ===\n" +
                      $"Location: [{gridX}, {gridY}]\n" +
                      $"Moisture: {soilMoisturePercent:F1}%\n" +
                      $"Temperature: {soilTemperatureF:F1}°F\n" +
                      $"Compaction: {soilCompaction:F1}%\n" +
                      $"pH: {soilPH:F1}\n" +
                      $"Thatch: {thatchDepthMM:F1}mm\n" +
                      $"--- Nutrients ---\n" +
                      $"Nitrogen: {nitrogenLevel:F1}\n" +
                      $"Phosphorus: {phosphorusLevel:F1}\n" +
                      $"Potassium: {potassiumLevel:F1}";
        
        OnTileInfoRequested?.Invoke(this, info);
    }
    
    /// <summary>
    /// Measure soil temperature - CRITICAL for preemergent timing!
    /// </summary>
    public void MeasureSoilTemperature()
    {
        string warning = "";
        
        if (soilTemperatureF < 50f)
        {
            warning = "\nPreemergent: Too early. Wait for 50°F.";
        }
        else if (soilTemperatureF >= 50f && soilTemperatureF < 55f)
        {
            warning = "\n★ OPTIMAL PREEMERGENT WINDOW! ★\nApply now before crabgrass germinates!";
        }
        else if (soilTemperatureF >= 55f && soilTemperatureF < 60f)
        {
            warning = "\n⚠ LATE WINDOW - Apply immediately!\nCrabgrass germination imminent.";
        }
        else
        {
            warning = "\n❌ TOO LATE for preemergent.\nCrabgrass is germinating. Use postemergent.";
        }
        
        string info = $"Soil Temperature: {soilTemperatureF:F1}°F{warning}";
        OnTileInfoRequested?.Invoke(this, info);
        OnSoilTemperatureRead?.Invoke(this, soilTemperatureF);
    }
    
    // ==================== SIMULATION UPDATES ====================
    
    /// <summary>
    /// Called by TimeManager each simulation tick.
    /// Updates grass growth based on Growing Degree Days.
    /// </summary>
    public void SimulationTick(float gddAccumulated, float airTempF, float rainfall_mm)
    {
        UpdateSoilConditions(airTempF, rainfall_mm);
        UpdateGrassGrowth(gddAccumulated);
        UpdateWeedPressure();
        DegradeProducts();
        UpdateVisuals();
    }
    
    private void UpdateSoilConditions(float airTempF, float rainfall_mm)
    {
        // Soil temperature lags air temperature
        soilTemperatureF = Mathf.Lerp(soilTemperatureF, airTempF, 0.1f);
        
        // Rainfall adds moisture
        soilMoisturePercent = Mathf.Min(100f, soilMoisturePercent + rainfall_mm * 0.5f);
        
        // Evaporation (faster in high temps)
        float evaporation = (airTempF - 50f) * 0.01f;
        soilMoisturePercent = Mathf.Max(0f, soilMoisturePercent - evaporation);
    }
    
    private void UpdateGrassGrowth(float gdd)
    {
        // Kentucky Bluegrass growth rate based on GDD
        // Optimal growth: 50-75°F air temp (base 32°F for GDD calculation)
        
        if (gdd <= 0 || grassHealth < 10f) return;
        
        // Growth rate modified by health, nutrients, moisture
        float growthModifier = (grassHealth / 100f) * 
                               (nitrogenLevel / 100f) * 
                               Mathf.Clamp01(soilMoisturePercent / 50f);
        
        // Compaction reduces growth
        growthModifier *= (1f - soilCompaction / 200f);
        
        // Thatch over 12mm reduces growth
        if (thatchDepthMM > 12f)
        {
            growthModifier *= 0.8f;
        }
        
        // KBG grows approximately 2-6 inches per month in optimal conditions
        // Convert GDD to growth: roughly 0.5mm per GDD unit at full health
        float growthMM = gdd * 0.5f * growthModifier;
        
        grassHeightMM = Mathf.Min(150, grassHeightMM + Mathf.RoundToInt(growthMM));
        
        // Consume nitrogen as grass grows
        nitrogenLevel = Mathf.Max(0f, nitrogenLevel - growthMM * 0.1f);
        
        // Update lifecycle
        UpdateGrassLifecycle();
    }
    
    private void UpdateGrassLifecycle()
    {
        if (grassDensity < 20f)
        {
            grassLifecycle = PlantLifecycle.Dead;
        }
        else if (grassHeightMM < 30 && grassLifecycle != PlantLifecycle.Seedling)
        {
            grassLifecycle = PlantLifecycle.Stressed;
        }
        else if (grassHealth < 30f)
        {
            grassLifecycle = PlantLifecycle.Stressed;
        }
        else
        {
            grassLifecycle = PlantLifecycle.Mature;
        }
    }
    
    private void UpdateWeedPressure()
    {
        // Crabgrass germination check
        if (!hasPreemergentBarrier && 
            soilTemperatureF >= CRABGRASS_GERMINATION_TEMP_F &&
            crabgrassStage == WeedLifecycle.None &&
            grassDensity < 90f) // Weak turf allows weed invasion
        {
            // Crabgrass starts germinating
            crabgrassStage = WeedLifecycle.Seedling;
            crabgrassPressure = 10f;
            
            Debug.Log($"Tile [{gridX},{gridY}]: Crabgrass germinating! Soil temp reached {soilTemperatureF}°F.");
        }
        
        // Existing crabgrass spreads
        if (crabgrassStage != WeedLifecycle.None && soilTemperatureF > 60f)
        {
            float spreadRate = (100f - grassDensity) * 0.01f; // Spreads faster in thin turf
            crabgrassPressure = Mathf.Min(100f, crabgrassPressure + spreadRate);
            
            // Progress lifecycle
            if (crabgrassPressure > 30f && crabgrassStage == WeedLifecycle.Seedling)
            {
                crabgrassStage = WeedLifecycle.Juvenile;
            }
            else if (crabgrassPressure > 60f && crabgrassStage == WeedLifecycle.Juvenile)
            {
                crabgrassStage = WeedLifecycle.Mature;
            }
            
            // High weed pressure damages grass
            if (crabgrassPressure > 50f)
            {
                grassHealth = Mathf.Max(0f, grassHealth - crabgrassPressure * 0.01f);
                grassDensity = Mathf.Max(0f, grassDensity - crabgrassPressure * 0.005f);
            }
        }
    }
    
    private void DegradeProducts()
    {
        // Preemergent barrier degrades over time (typically lasts 3-4 months)
        if (hasPreemergentBarrier)
        {
            preemergentStrength -= 0.5f; // Per simulation tick
            
            if (preemergentStrength <= 0f)
            {
                hasPreemergentBarrier = false;
                preemergentStrength = 0f;
            }
        }
    }
    
    private void ApplyStress(float amount)
    {
        grassHealth = Mathf.Max(0f, grassHealth - amount);
        
        // Severe stress reduces density
        if (grassHealth < 30f)
        {
            grassDensity = Mathf.Max(0f, grassDensity - amount * 0.2f);
        }
    }
    
    // ==================== VISUALS ====================
    
    private void UpdateVisuals()
    {
        if (grassRenderer != null)
        {
            // Color based on health
            Color grassColor = Color.Lerp(
                new Color(0.6f, 0.5f, 0.2f), // Brown/dead
                new Color(0.2f, 0.6f, 0.2f), // Healthy green
                grassHealth / 100f
            );
            
            // Nitrogen affects color intensity
            if (nitrogenLevel > 70f)
            {
                grassColor = Color.Lerp(grassColor, new Color(0.1f, 0.5f, 0.1f), 0.3f);
            }
            
            grassRenderer.material.color = grassColor;
            
            // Height affects grass shader (if using custom grass shader)
            grassRenderer.material.SetFloat("_GrassHeight", grassHeightMM / 100f);
        }
        
        // Show/hide weeds based on pressure
        if (weedObjects != null)
        {
            for (int i = 0; i < weedObjects.Length; i++)
            {
                if (weedObjects[i] != null)
                {
                    float threshold = (i + 1) * (100f / weedObjects.Length);
                    weedObjects[i].SetActive(crabgrassPressure >= threshold);
                }
            }
        }
    }
    
    // ==================== GETTERS ====================
    
    public int GetGrassHeightMM() => grassHeightMM;
    public float GetGrassHealth() => grassHealth;
    public float GetGrassDensity() => grassDensity;
    public float GetSoilTemperatureFahrenheit() => soilTemperatureF;
    public float GetSoilMoisture() => soilMoisturePercent;
    public float GetCrabgrassPressure() => crabgrassPressure;
    public bool HasPreemergentBarrier() => hasPreemergentBarrier;
    public Vector2Int GetGridPosition() => new Vector2Int(gridX, gridY);
    public PlantLifecycle GetGrassLifecycle() => grassLifecycle;
    public WeedLifecycle GetCrabgrassStage() => crabgrassStage;
}

/// <summary>
/// Lifecycle stages for grass plants.
/// Per project standard.
/// </summary>
public enum PlantLifecycle
{
    Seedling,   // Just germinated
    Juvenile,   // Establishing
    Mature,     // Full growth
    Stressed,   // Under environmental stress
    Dormant,    // Winter dormancy
    Dead        // No recovery possible
}

/// <summary>
/// Lifecycle stages for weed plants (crabgrass).
/// </summary>
public enum WeedLifecycle
{
    None,       // No weeds present
    Seedling,   // Just germinated - most vulnerable
    Juvenile,   // 2-4 tillers - still treatable
    Mature,     // Fully established - resistant
    Seeding     // Producing seeds - will spread
}
