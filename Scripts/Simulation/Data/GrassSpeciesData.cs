using UnityEngine;

namespace LawnCareSimulator.Simulation
{
    /// <summary>
    /// ScriptableObject containing all parameters for a grass species.
    /// Create instances via: Right-click → Create → Lawn Simulator → Grass Species
    /// </summary>
    [CreateAssetMenu(fileName = "GrassSpecies_", menuName = "Lawn Simulator/Grass Species", order = 1)]
    public class GrassSpeciesData : ScriptableObject
    {
        [Header("Identity")]
        public string speciesId;                    // Unique identifier (e.g., "kentucky_bluegrass")
        public string displayName;                  // Display name (e.g., "Kentucky Bluegrass")
        public string scientificName;               // Scientific name (e.g., "Poa pratensis")
        [TextArea(3, 6)]
        public string description;                  // Educational description

        [Header("Growth Parameters")]
        [Tooltip("Base growth rate in millimeters per day under optimal conditions")]
        public float baseGrowthRateMmPerDay = 3.5f;

        [Tooltip("Optimal temperature range in Celsius")]
        public Vector2 optimalTempC = new Vector2(15f, 24f);

        [Tooltip("Minimum temperature for growth (Celsius)")]
        public float minGrowthTempC = 5f;

        [Tooltip("Maximum temperature for growth (Celsius)")]
        public float maxGrowthTempC = 35f;

        [Tooltip("Temperature at which plant enters dormancy")]
        public float dormancyTempC = 0f;

        [Tooltip("Shade tolerance: 0-100% (higher = more tolerant)")]
        [Range(0f, 100f)]
        public float shadeTolerancePercent = 40f;

        [Tooltip("Drought tolerance: 0-100% (higher = more tolerant)")]
        [Range(0f, 100f)]
        public float droughtTolerancePercent = 50f;

        [Tooltip("Maximum blade height in millimeters")]
        public float maxHeightMm = 100f;

        [Tooltip("Recommended mowing height in millimeters")]
        public Vector2 recommendedMowHeightMm = new Vector2(60f, 80f);

        [Tooltip("Days required for seed germination")]
        public int germinationDays = 14;

        [Header("Resource Requirements")]
        [Tooltip("Water consumption in mm per day under optimal conditions")]
        public float waterConsumptionMmPerDay = 4.0f;

        [Tooltip("Nitrogen uptake per day (arbitrary units 0-100 scale)")]
        public float nitrogenUptakePerDay = 0.5f;

        [Tooltip("Phosphorus uptake per day")]
        public float phosphorusUptakePerDay = 0.2f;

        [Tooltip("Potassium uptake per day")]
        public float potassiumUptakePerDay = 0.3f;

        [Tooltip("Optimal soil pH range")]
        public Vector2 optimalPH = new Vector2(6.0f, 7.0f);

        [Tooltip("Minimum daily sun hours required")]
        public float minSunHours = 6f;

        [Header("Appearance")]
        [Tooltip("Average blade width in millimeters")]
        public float bladeWidthMm = 3f;

        [Tooltip("Color when healthy")]
        public Color healthyColor = new Color(0.13f, 0.55f, 0.13f);  // Forest green

        [Tooltip("Color when stressed")]
        public Color stressedColor = new Color(0.56f, 0.93f, 0.56f); // Light green

        [Tooltip("Color when dormant")]
        public Color dormantColor = new Color(0.72f, 0.65f, 0.42f);  // Tan/brown

        [Tooltip("Color when dead")]
        public Color deadColor = new Color(0.55f, 0.47f, 0.40f);     // Dark brown

        [Tooltip("Texture variation for visual diversity (0-1)")]
        [Range(0f, 1f)]
        public float textureVariation = 0.3f;

        [Header("Classification")]
        [Tooltip("Grass season type")]
        public GrassSeasonType seasonType = GrassSeasonType.CoolSeason;

        [Tooltip("Growth habit")]
        public GrowthHabit growthHabit = GrowthHabit.Bunch;

        [Header("Special Properties")]
        [Tooltip("Wear tolerance (foot traffic)")]
        [Range(0f, 100f)]
        public float wearTolerance = 50f;

        [Tooltip("Salt tolerance")]
        [Range(0f, 100f)]
        public float saltTolerance = 30f;

        [Tooltip("Disease resistance (higher = more resistant)")]
        [Range(0f, 100f)]
        public float diseaseResistance = 50f;

        [Header("Unlock Requirements")]
        [Tooltip("Player level required to unlock this species")]
        public int unlockLevel = 1;

        [Tooltip("Currency cost to unlock (0 = unlocked by default)")]
        public int unlockCost = 0;

        /// <summary>
        /// Calculate temperature growth modifier
        /// Returns 0.0 (no growth) to 1.0 (optimal growth)
        /// </summary>
        public float GetTemperatureModifier(float currentTempC)
        {
            // Outside growth range
            if (currentTempC < minGrowthTempC || currentTempC > maxGrowthTempC)
                return 0f;

            // In optimal range
            if (currentTempC >= optimalTempC.x && currentTempC <= optimalTempC.y)
                return 1f;

            // Ramp up from min to optimal
            if (currentTempC < optimalTempC.x)
            {
                float range = optimalTempC.x - minGrowthTempC;
                float progress = currentTempC - minGrowthTempC;
                return progress / range;
            }

            // Ramp down from optimal to max
            if (currentTempC > optimalTempC.y)
            {
                float range = maxGrowthTempC - optimalTempC.y;
                float progress = maxGrowthTempC - currentTempC;
                return progress / range;
            }

            return 1f; // Shouldn't reach here
        }

        /// <summary>
        /// Calculate water stress modifier
        /// Returns 0.0 (severe stress) to 1.0 (no stress)
        /// </summary>
        public float GetWaterModifier(float soilMoisturePercent)
        {
            // Optimal moisture: 60-100%
            if (soilMoisturePercent >= 60f && soilMoisturePercent <= 100f)
                return 1f;

            // Too dry
            if (soilMoisturePercent < 60f)
            {
                float droughtResistance = droughtTolerancePercent / 100f;
                float wilting Point = 20f + (droughtResistance * 20f); // 20-40% depending on tolerance

                if (soilMoisturePercent < wiltingPoint)
                    return 0f; // Severe stress

                // Linear reduction from optimal to wilting
                return (soilMoisturePercent - wiltingPoint) / (60f - wiltingPoint);
            }

            // Too wet (over 100% = waterlogged)
            if (soilMoisturePercent > 100f)
            {
                // Gradual decline with waterlogging
                float excess = soilMoisturePercent - 100f;
                return Mathf.Max(0f, 1f - (excess / 100f));
            }

            return 1f;
        }

        /// <summary>
        /// Calculate light modifier based on daily sun hours
        /// </summary>
        public float GetLightModifier(float dailySunHours)
        {
            float shadeTolerance = shadeTolerancePercent / 100f;
            float adjustedMinSun = minSunHours * (1f - shadeTolerance * 0.5f);

            if (dailySunHours >= minSunHours)
                return 1f;

            if (dailySunHours < adjustedMinSun)
                return 0.2f; // Severe light stress

            // Linear ramp
            return 0.2f + 0.8f * ((dailySunHours - adjustedMinSun) / (minSunHours - adjustedMinSun));
        }

        /// <summary>
        /// Get color based on health and lifecycle
        /// </summary>
        public Color GetColorForState(float healthPercent, PlantLifecycle lifecycle)
        {
            if (lifecycle == PlantLifecycle.Dead)
                return deadColor;

            if (lifecycle == PlantLifecycle.Dormant)
                return dormantColor;

            // Interpolate between stressed and healthy based on health
            float t = healthPercent / 100f;
            return Color.Lerp(stressedColor, healthyColor, t);
        }

        /// <summary>
        /// Validate data integrity
        /// </summary>
        private void OnValidate()
        {
            // Ensure optimal range is valid
            if (optimalTempC.x > optimalTempC.y)
            {
                float temp = optimalTempC.x;
                optimalTempC.x = optimalTempC.y;
                optimalTempC.y = temp;
            }

            // Ensure optimal is within min/max
            if (optimalTempC.x < minGrowthTempC)
                optimalTempC.x = minGrowthTempC;

            if (optimalTempC.y > maxGrowthTempC)
                optimalTempC.y = maxGrowthTempC;

            // Validate pH range
            if (optimalPH.x > optimalPH.y)
            {
                float temp = optimalPH.x;
                optimalPH.x = optimalPH.y;
                optimalPH.y = temp;
            }
        }
    }

    /// <summary>
    /// Grass season classification
    /// </summary>
    public enum GrassSeasonType
    {
        CoolSeason,     // Thrives in spring/fall, stressed in summer
        WarmSeason,     // Thrives in summer, dormant in winter
        Transition      // Tolerates both (rare)
    }

    /// <summary>
    /// Growth habit/spread pattern
    /// </summary>
    public enum GrowthHabit
    {
        Bunch,          // Grows in clumps (e.g., Tall Fescue)
        Rhizome,        // Spreads via underground stems (e.g., Kentucky Bluegrass)
        Stolon,         // Spreads via above-ground runners (e.g., Bermuda)
        Both            // Both rhizomes and stolons (very aggressive)
    }
}
