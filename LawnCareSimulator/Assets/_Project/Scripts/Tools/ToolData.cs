using UnityEngine;

/// <summary>
/// ScriptableObject defining a lawn care tool's properties.
/// Create new tools via Assets > Create > LawnCare > Tool Data
/// </summary>
[CreateAssetMenu(fileName = "NewTool", menuName = "LawnCare/Tool Data")]
public class ToolData : ScriptableObject
{
    [Header("Basic Info")]
    public string toolName = "New Tool";
    public string description = "Tool description";
    public Sprite icon;
    public GameObject modelPrefab; // 3D model held by player
    
    [Header("Tool Type")]
    public ToolType toolType;
    
    [Header("Usage Settings")]
    [Tooltip("Time in seconds to complete one use action")]
    public float useDuration = 1f;
    
    [Tooltip("Cooldown between uses in seconds")]
    public float cooldown = 0.5f;
    
    [Tooltip("Range in meters the tool can reach")]
    public float range = 2f;
    
    [Tooltip("Area of effect radius in meters (0 = single tile)")]
    public float areaOfEffect = 0f;
    
    [Header("Mower Settings (if applicable)")]
    [Tooltip("Target cutting height in millimeters")]
    [Range(25, 100)]
    public int cuttingHeightMM = 75;
    
    [Header("Spreader Settings (if applicable)")]
    [Tooltip("Application rate per square meter")]
    public float applicationRate = 1f;
    
    [Header("Product Type (for spreader/sprayer)")]
    public ProductType productType;
    
    [Header("Audio")]
    public AudioClip useSound;
    public AudioClip startSound;
    public AudioClip stopSound;
    
    [Header("Animation")]
    public string useAnimationTrigger = "Use";
}

/// <summary>
/// Categories of lawn care tools
/// </summary>
public enum ToolType
{
    None,
    Mower,          // Cuts grass to target height
    Spreader,       // Applies granular products (fertilizer, preemergent)
    Sprayer,        // Applies liquid products (postemergent, fungicide)
    Aerator,        // Improves soil compaction
    Dethatcher,     // Removes thatch layer
    Rake,           // Manual debris removal
    Soil_Probe,     // Measures soil conditions
    Thermometer     // Measures soil temperature (critical for preemergent timing!)
}

/// <summary>
/// Types of products that can be applied
/// </summary>
public enum ProductType
{
    None,
    
    // Fertilizers
    Nitrogen_Quick,     // Fast-release nitrogen
    Nitrogen_Slow,      // Slow-release nitrogen  
    Balanced_Fertilizer,// N-P-K balanced
    Starter_Fertilizer, // High phosphorus for new lawns
    Winterizer,         // Fall fertilizer
    
    // Herbicides - Preemergent
    Preemergent_Crabgrass,  // Apply when soil temp hits 55°F
    
    // Herbicides - Postemergent  
    Postemergent_Broadleaf, // For dandelions, clover
    Postemergent_Grassy,    // For crabgrass after emergence
    
    // Other
    Lime,               // Raises soil pH
    Sulfur,             // Lowers soil pH
    Fungicide,          // Treats disease
    Insecticide,        // Treats grubs, etc.
    Seed_KentuckyBlue   // Overseeding
}
