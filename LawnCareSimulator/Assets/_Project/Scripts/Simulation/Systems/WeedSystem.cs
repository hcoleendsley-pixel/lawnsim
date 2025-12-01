using UnityEngine;

namespace LawnCareSimulator.Simulation
{
    /// <summary>
    /// Manages weed pressure (crabgrass) and herbicide applications for lawn simulation.
    /// Based on real turfgrass management principles from Iowa State University Extension.
    /// </summary>
    public class WeedSystem : MonoBehaviour
    {
        [Header("References")]
        private WeatherSystem weatherSystem;
        private LawnGrid lawnGrid;

        [Header("Crabgrass Germination")]
        [Tooltip("Soil temp threshold for germination (°F)")]
        public float germinationTempMin = 55f;

        [Tooltip("Optimal germination temperature (°F)")]
        public float germinationTempOptimal = 60f;

        [Tooltip("Days above threshold before germination possible")]
        public int daysForGermination = 3;

        [Tooltip("Daily germination probability at optimal temp")]
        [Range(0f, 1f)]
        public float baseGerminationChance = 0.25f;

        [Tooltip("Natural weed pressure (base infestation level)")]
        [Range(0f, 0.5f)]
        public float naturalWeedPressure = 0.15f;

        [Header("Crabgrass Growth")]
        [Tooltip("Daily biomass accumulation rate")]
        public float growthRatePerDay = 0.12f;

        [Tooltip("Optimal growth temperature (°F)")]
        public float optimalGrowthTemp = 85f;

        [Tooltip("Biomass required before spreading to increase density")]
        public float biomassForSpread = 1.5f;

        [Header("Competition Effects")]
        [Tooltip("Health loss % per day per density unit")]
        public float healthLossPerDensity = 0.8f;

        [Tooltip("Density threshold for severe competition")]
        public float severeInfestationThreshold = 0.7f;

        [Tooltip("Extra health loss when severely infested")]
        public float severeHealthLoss = 1.5f;

        [Header("Herbicide Parameters")]
        [Tooltip("Preemergent initial effectiveness (0-1)")]
        [Range(0f, 1f)]
        public float preemergentInitialEffectiveness = 0.95f;

        [Tooltip("Preemergent duration in days")]
        public int preemergentDuration = 90;

        [Tooltip("Postemergent kill rate (0-1)")]
        [Range(0f, 1f)]
        public float postemergentKillRate = 0.85f;

        private System.Random rng = new System.Random();

        void Start()
        {
            weatherSystem = FindObjectOfType<WeatherSystem>();
            lawnGrid = FindObjectOfType<LawnGrid>();

            if (weatherSystem == null || lawnGrid == null)
            {
                Debug.LogError("WeedSystem: Missing WeatherSystem or LawnGrid!");
                enabled = false;
            }
        }

        /// <summary>
        /// Call this once per simulated day to update all weed states
        /// </summary>
        public void UpdateDaily()
        {
            if (weatherSystem == null || lawnGrid == null)
                return;

            float soilTemp = weatherSystem.GetSoilTemperatureFahrenheit();

            for (int x = 0; x < lawnGrid.Width; x++)
            {
                for (int y = 0; y < lawnGrid.Height; y++)
                {
                    GrassCellState cell = lawnGrid.GetCell(x, y);
                    if (cell != null)
                    {
                        ProcessCellWeeds(cell, soilTemp);
                    }
                }
            }
        }

        private void ProcessCellWeeds(GrassCellState cell, float soilTemp)
        {
            WeedState weeds = cell.weedState;

            // Update herbicide protection
            UpdatePreemergentProtection(weeds);

            // Germination logic (spring/summer)
            if (!weeds.hasGerminated)
            {
                ProcessGermination(weeds, soilTemp);
            }

            // Growth of established weeds
            if (weeds.hasGerminated && weeds.crabgrassDensity > 0)
            {
                GrowCrabgrass(weeds, soilTemp);
                weeds.daysOld++;
            }

            // Competition stress on grass
            if (weeds.crabgrassDensity > 0.01f)
            {
                ApplyCompetitionStress(cell, weeds);
            }
        }

        private void ProcessGermination(WeedState weeds, float soilTemp)
        {
            // Check if preemergent is protecting
            if (weeds.hasPreemergentProtection)
            {
                float blockChance = weeds.preemergentEffectiveness;
                if (rng.NextDouble() < blockChance)
                {
                    return; // Herbicide blocks germination
                }
            }

            // Track warm soil days
            if (soilTemp >= germinationTempMin)
            {
                weeds.daysAboveGerminationTemp++;
            }
            else if (soilTemp < germinationTempMin - 5f)
            {
                weeds.daysAboveGerminationTemp = Mathf.Max(0, weeds.daysAboveGerminationTemp - 1);
            }

            // Attempt germination after threshold met
            if (weeds.daysAboveGerminationTemp >= daysForGermination)
            {
                TryGermination(weeds, soilTemp);
            }
        }

        private void TryGermination(WeedState weeds, float soilTemp)
        {
            // Temperature factor (0-1)
            float tempFactor = Mathf.Clamp01(
                (soilTemp - germinationTempMin) / (germinationTempOptimal - germinationTempMin)
            );

            // Adjusted chance
            float germinationChance = baseGerminationChance * tempFactor;

            // Germination event
            if (rng.NextDouble() < germinationChance)
            {
                weeds.hasGerminated = true;
                weeds.crabgrassDensity = naturalWeedPressure + RandomRange(0f, 0.1f);
                weeds.weedBiomass = 0f;
                weeds.daysOld = 0;

                Debug.Log($"Crabgrass germinated! Initial density: {weeds.crabgrassDensity:F2}");
            }
        }

        private void GrowCrabgrass(WeedState weeds, float soilTemp)
        {
            // Temperature growth factor (peaks at 85°F)
            float tempDeviation = Mathf.Abs(soilTemp - optimalGrowthTemp);
            float tempFactor = Mathf.Clamp01(1f - (tempDeviation / 30f));

            // Accumulate biomass
            float dailyGrowth = growthRatePerDay * tempFactor;
            weeds.weedBiomass += dailyGrowth;

            // Spread when biomass threshold reached
            if (weeds.weedBiomass >= biomassForSpread)
            {
                float densityIncrease = 0.08f;
                weeds.crabgrassDensity = Mathf.Min(1f, weeds.crabgrassDensity + densityIncrease);
                weeds.weedBiomass -= biomassForSpread; // Reset accumulator

                Debug.Log($"Crabgrass spread! New density: {weeds.crabgrassDensity:F2}");
            }

            // Mature plants produce seed (late summer reseeding)
            if (weeds.daysOld > 60 && rng.NextDouble() < 0.05f) // 5% chance per day
            {
                weeds.crabgrassDensity = Mathf.Min(1f, weeds.crabgrassDensity + 0.05f);
            }
        }

        private float RandomRange(float min, float max)
        {
            return min + (float)rng.NextDouble() * (max - min);
        }

        private void ApplyCompetitionStress(GrassCellState cell, WeedState weeds)
        {
            // Base competition
            float healthLoss = healthLossPerDensity * weeds.crabgrassDensity;

            // Severe infestation penalty
            if (weeds.crabgrassDensity > severeInfestationThreshold)
            {
                healthLoss += severeHealthLoss;
            }

            // Apply to grass health
            cell.healthPercent = Mathf.Max(0f, cell.healthPercent - healthLoss);
        }

        private void UpdatePreemergentProtection(WeedState weeds)
        {
            if (!weeds.hasPreemergentProtection)
                return;

            weeds.daysPreemergentApplied++;

            // Degrade effectiveness over time (linear decay)
            float ageRatio = (float)weeds.daysPreemergentApplied / weeds.preemergentDuration;
            weeds.preemergentEffectiveness = Mathf.Lerp(
                preemergentInitialEffectiveness,
                0f,
                ageRatio
            );

            // Remove protection when expired
            if (weeds.daysPreemergentApplied >= weeds.preemergentDuration)
            {
                weeds.hasPreemergentProtection = false;
                weeds.preemergentEffectiveness = 0f;
                Debug.Log("Preemergent protection expired");
            }
        }

        // ==================== PUBLIC HERBICIDE METHODS ====================

        /// <summary>
        /// Apply preemergent herbicide to prevent germination.
        /// Best timing: early spring before soil hits 55°F (typically early April in Iowa).
        /// </summary>
        public void ApplyPreemergentHerbicide(int x, int y)
        {
            GrassCellState cell = lawnGrid.GetCell(x, y);
            if (cell == null) return;

            WeedState weeds = cell.weedState;

            // Reset germination progress
            weeds.daysAboveGerminationTemp = 0;

            // Apply protection
            weeds.hasPreemergentProtection = true;
            weeds.preemergentEffectiveness = preemergentInitialEffectiveness;
            weeds.daysPreemergentApplied = 0;
            weeds.preemergentDuration = preemergentDuration;

            Debug.Log($"Applied preemergent at ({x},{y}). Protection: {preemergentDuration} days");
        }

        /// <summary>
        /// Apply preemergent herbicide to entire lawn (broadcast application).
        /// </summary>
        public void ApplyPreemergentBroadcast()
        {
            int cellsProtected = 0;

            for (int x = 0; x < lawnGrid.Width; x++)
            {
                for (int y = 0; y < lawnGrid.Height; y++)
                {
                    ApplyPreemergentHerbicide(x, y);
                    cellsProtected++;
                }
            }

            Debug.Log($"Broadcast preemergent applied to {cellsProtected} cells");
        }

        /// <summary>
        /// Apply postemergent herbicide to kill existing weeds.
        /// Works on germinated crabgrass. May need multiple applications for heavy infestations.
        /// </summary>
        public void ApplyPostemergentHerbicide(int x, int y)
        {
            GrassCellState cell = lawnGrid.GetCell(x, y);
            if (cell == null) return;

            WeedState weeds = cell.weedState;

            if (!weeds.hasGerminated || weeds.crabgrassDensity <= 0)
            {
                Debug.Log($"No weeds at ({x},{y}) to treat");
                return;
            }

            // Kill percentage of weeds
            float initialDensity = weeds.crabgrassDensity;
            weeds.crabgrassDensity *= (1f - postemergentKillRate);
            weeds.weedBiomass *= (1f - postemergentKillRate);

            // Clear if nearly eradicated
            if (weeds.crabgrassDensity < 0.05f)
            {
                weeds.crabgrassDensity = 0f;
                weeds.weedBiomass = 0f;
                weeds.hasGerminated = false;
                weeds.daysOld = 0;
            }

            Debug.Log($"Postemergent at ({x},{y}): {initialDensity:F2} → {weeds.crabgrassDensity:F2}");
        }

        /// <summary>
        /// Apply postemergent herbicide to all infested cells (spot treatment broadcast).
        /// </summary>
        public void ApplyPostemergentBroadcast()
        {
            int cellsTreated = 0;
            float totalDensityBefore = 0f;
            float totalDensityAfter = 0f;

            for (int x = 0; x < lawnGrid.Width; x++)
            {
                for (int y = 0; y < lawnGrid.Height; y++)
                {
                    GrassCellState cell = lawnGrid.GetCell(x, y);
                    if (cell == null) continue;

                    WeedState weeds = cell.weedState;

                    if (weeds.hasGerminated && weeds.crabgrassDensity > 0)
                    {
                        totalDensityBefore += weeds.crabgrassDensity;
                        ApplyPostemergentHerbicide(x, y);
                        totalDensityAfter += weeds.crabgrassDensity;
                        cellsTreated++;
                    }
                }
            }

            if (cellsTreated > 0)
            {
                Debug.Log($"Broadcast postemergent: {cellsTreated} cells treated. " +
                          $"Avg density {totalDensityBefore/cellsTreated:F2} → {totalDensityAfter/cellsTreated:F2}");
            }
            else
            {
                Debug.Log("No weeds found to treat");
            }
        }

        // ==================== UTILITY METHODS ====================

        /// <summary>
        /// Get average weed infestation level across entire lawn.
        /// Returns 0-1 where 0 is no weeds and 1 is complete infestation.
        /// </summary>
        public float GetAverageWeedDensity()
        {
            float totalDensity = 0f;
            int cellCount = lawnGrid.Width * lawnGrid.Height;

            for (int x = 0; x < lawnGrid.Width; x++)
            {
                for (int y = 0; y < lawnGrid.Height; y++)
                {
                    GrassCellState cell = lawnGrid.GetCell(x, y);
                    if (cell != null)
                    {
                        totalDensity += cell.weedState.crabgrassDensity;
                    }
                }
            }

            return totalDensity / cellCount;
        }

        /// <summary>
        /// Count cells with visible weed infestation (>5% density).
        /// </summary>
        public int GetInfestedCellCount()
        {
            int count = 0;

            for (int x = 0; x < lawnGrid.Width; x++)
            {
                for (int y = 0; y < lawnGrid.Height; y++)
                {
                    GrassCellState cell = lawnGrid.GetCell(x, y);
                    if (cell != null && cell.weedState.crabgrassDensity > 0.05f)
                        count++;
                }
            }

            return count;
        }

        /// <summary>
        /// Get percentage of lawn that is protected by preemergent herbicide.
        /// </summary>
        public float GetPreemergentCoveragePercent()
        {
            int protectedCells = 0;
            int totalCells = lawnGrid.Width * lawnGrid.Height;

            for (int x = 0; x < lawnGrid.Width; x++)
            {
                for (int y = 0; y < lawnGrid.Height; y++)
                {
                    GrassCellState cell = lawnGrid.GetCell(x, y);
                    if (cell != null && cell.weedState.hasPreemergentProtection)
                        protectedCells++;
                }
            }

            return (float)protectedCells / totalCells * 100f;
        }
    }
}
