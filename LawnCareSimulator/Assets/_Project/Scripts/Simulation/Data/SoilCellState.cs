using System;
using UnityEngine;

namespace LawnCareSimulator.Simulation
{
    /// <summary>
    /// Represents soil state for a single grid cell.
    /// Tracks moisture, nutrients, temperature, and physical properties.
    /// </summary>
    [Serializable]
    public class SoilCellState
    {
        [Header("Position")]
        public int x;
        public int y;

        [Header("Moisture")]
        [Range(0f, 200f)]
        public float moisturePercent;           // 0-100 = normal, >100 = saturated, <0 = impossible

        [Header("Temperature")]
        public float temperatureC;              // Soil temperature (lags air temperature)

        [Header("Nutrients (0-100 scale)")]
        [Range(0f, 100f)]
        public float nitrogenLevel;             // N
        [Range(0f, 100f)]
        public float phosphorusLevel;           // P
        [Range(0f, 100f)]
        public float potassiumLevel;            // K

        [Header("Soil Properties")]
        [Range(4f, 9f)]
        public float pH;                        // 4-9 range, 6-7 optimal for most grass
        [Range(0f, 20f)]
        public float organicMatterPercent;      // Affects water retention, nutrient cycling
        [Range(0f, 100f)]
        public float compactionLevel;           // 0 = loose, 100 = severely compacted
        public float drainageRate;              // mm/hour (sandy = high, clay = low)

        [Header("Applied Products")]
        public bool preEmergentActive;          // Pre-emergent herbicide present
        public float preEmergentStrength;       // Effectiveness 0-100
        public int preEmergentTicksRemaining;   // Duration remaining

        // Constructor
        public SoilCellState(int gridX, int gridY, SoilType soilType = SoilType.Loam)
        {
            x = gridX;
            y = gridY;

            // Default to moderate moisture
            moisturePercent = 60f;
            temperatureC = 15f;

            // Start with moderate fertility
            nitrogenLevel = 50f;
            phosphorusLevel = 50f;
            potassiumLevel = 50f;

            // Default properties based on soil type
            ApplySoilTypeDefaults(soilType);

            preEmergentActive = false;
            preEmergentStrength = 0f;
            preEmergentTicksRemaining = 0;
        }

        /// <summary>
        /// Apply default properties based on soil type
        /// </summary>
        private void ApplySoilTypeDefaults(SoilType soilType)
        {
            switch (soilType)
            {
                case SoilType.Sand:
                    pH = 6.5f;
                    organicMatterPercent = 2f;
                    compactionLevel = 10f;
                    drainageRate = 25f;         // Fast drainage
                    break;

                case SoilType.Clay:
                    pH = 6.8f;
                    organicMatterPercent = 5f;
                    compactionLevel = 60f;      // Prone to compaction
                    drainageRate = 2f;          // Slow drainage
                    break;

                case SoilType.Loam:
                default:
                    pH = 6.5f;
                    organicMatterPercent = 4f;
                    compactionLevel = 30f;
                    drainageRate = 10f;         // Moderate drainage
                    break;

                case SoilType.SandyLoam:
                    pH = 6.3f;
                    organicMatterPercent = 3f;
                    compactionLevel = 20f;
                    drainageRate = 15f;
                    break;

                case SoilType.ClayLoam:
                    pH = 6.7f;
                    organicMatterPercent = 5f;
                    compactionLevel = 45f;
                    drainageRate = 5f;
                    break;
            }
        }

        /// <summary>
        /// Add moisture from rainfall or irrigation
        /// </summary>
        public void AddWater(float amountMm)
        {
            moisturePercent += amountMm;
            moisturePercent = Mathf.Clamp(moisturePercent, 0f, 200f);
        }

        /// <summary>
        /// Remove moisture (evaporation, plant uptake, drainage)
        /// </summary>
        public void RemoveWater(float amountMm)
        {
            moisturePercent -= amountMm;
            moisturePercent = Mathf.Max(0f, moisturePercent);
        }

        /// <summary>
        /// Add nutrients (from fertilizer)
        /// </summary>
        public void AddNutrients(float nitrogen, float phosphorus, float potassium)
        {
            nitrogenLevel = Mathf.Clamp(nitrogenLevel + nitrogen, 0f, 100f);
            phosphorusLevel = Mathf.Clamp(phosphorusLevel + phosphorus, 0f, 100f);
            potassiumLevel = Mathf.Clamp(potassiumLevel + potassium, 0f, 100f);
        }

        /// <summary>
        /// Remove nutrients (plant uptake, leaching)
        /// </summary>
        public void ConsumeNutrients(float nitrogen, float phosphorus, float potassium)
        {
            nitrogenLevel = Mathf.Max(0f, nitrogenLevel - nitrogen);
            phosphorusLevel = Mathf.Max(0f, phosphorusLevel - phosphorus);
            potassiumLevel = Mathf.Max(0f, potassiumLevel - potassium);
        }

        /// <summary>
        /// Check if soil is waterlogged
        /// </summary>
        public bool IsWaterlogged()
        {
            return moisturePercent > 120f;
        }

        /// <summary>
        /// Check if soil is dry
        /// </summary>
        public bool IsDry()
        {
            return moisturePercent < 40f;
        }

        /// <summary>
        /// Check if pH is in optimal range for grass
        /// </summary>
        public bool IspHOptimal()
        {
            return pH >= 6.0f && pH <= 7.5f;
        }

        /// <summary>
        /// Get fertilizer need assessment
        /// </summary>
        public string GetFertilizerRecommendation()
        {
            if (nitrogenLevel < 30f) return "Low Nitrogen - Apply high-N fertilizer";
            if (phosphorusLevel < 30f) return "Low Phosphorus - Apply starter fertilizer";
            if (potassiumLevel < 30f) return "Low Potassium - Apply fall fertilizer";
            if (nitrogenLevel < 50f) return "Moderate Nitrogen - Light feeding recommended";
            return "Nutrients adequate";
        }
    }

    /// <summary>
    /// Soil texture types
    /// </summary>
    public enum SoilType
    {
        Sand,           // Fast draining, low nutrients
        SandyLoam,      // Good drainage, moderate fertility
        Loam,           // Ideal - balanced drainage and fertility
        ClayLoam,       // Slow drainage, high fertility
        Clay            // Very slow drainage, prone to compaction
    }
}
