using UnityEngine;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace LawnCareSimulator.Simulation
{
    /// <summary>
    /// Core system that simulates grass plant growth based on environmental conditions.
    /// Updates all grass cells each tick, applying growth models and lifecycle transitions.
    /// </summary>
    public class PlantGrowthSystem : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private LawnGrid lawnGrid;
        [SerializeField] private SoilGrid soilGrid;
        [SerializeField] private WeatherSystem weatherSystem;
        [SerializeField] private LightingSystem lightingSystem;

        [Header("Species Database")]
        [SerializeField] private List<GrassSpeciesData> availableSpecies;
        private Dictionary<string, GrassSpeciesData> speciesLookup;

        [Header("Settings")]
        [Tooltip("Ticks per day (96 = 15-minute ticks)")]
        [SerializeField] private int ticksPerDay = 96;

        [Tooltip("Enable multi-threading for growth calculations")]
        [SerializeField] private bool useMultiThreading = true;

        private void Awake()
        {
            // Build species lookup dictionary
            speciesLookup = new Dictionary<string, GrassSpeciesData>();
            foreach (var species in availableSpecies)
            {
                if (!speciesLookup.ContainsKey(species.speciesId))
                {
                    speciesLookup.Add(species.speciesId, species);
                }
            }
        }

        /// <summary>
        /// Update all grass cells for one simulation tick
        /// </summary>
        public void UpdateTick(int currentTick)
        {
            if (lawnGrid == null || soilGrid == null)
            {
                Debug.LogError("PlantGrowthSystem: Missing required references!");
                return;
            }

            // Update each grass cell
            GrassCellState[,] grassCells = lawnGrid.GetAllCells();
            SoilCellState[,] soilCells = soilGrid.GetAllCells();

            int width = grassCells.GetLength(0);
            int height = grassCells.GetLength(1);

            if (useMultiThreading)
            {
                Parallel.For(0, width, x =>
                {
                    for (int y = 0; y < height; y++)
                    {
                        UpdateGrassCell(
                            grassCells[x, y],
                            soilCells[x, y],
                            currentTick
                        );
                    }
                });
            }
            else
            {
                for (int x = 0; x < width; x++)
                {
                    for (int y = 0; y < height; y++)
                    {
                        UpdateGrassCell(
                            grassCells[x, y],
                            soilCells[x, y],
                            currentTick
                        );
                    }
                }
            }

            // Reset daily tracking at end of day
            if (currentTick % ticksPerDay == 0)
            {
                ResetDailyTracking(grassCells);
            }
        }

        /// <summary>
        /// Update a single grass cell
        /// </summary>
        private void UpdateGrassCell(GrassCellState cell, SoilCellState soil, int currentTick)
        {
            if (cell == null || soil == null) return;

            // Get species data
            if (!speciesLookup.TryGetValue(cell.speciesId, out GrassSpeciesData species))
            {
                Debug.LogWarning($"Unknown species: {cell.speciesId}");
                return;
            }

            // Increment age
            cell.ageInTicks++;

            // Update based on lifecycle stage
            switch (cell.lifecycle)
            {
                case PlantLifecycle.Seed:
                    UpdateSeedStage(cell, soil, species);
                    break;

                case PlantLifecycle.Germinating:
                    UpdateGerminatingStage(cell, soil, species);
                    break;

                case PlantLifecycle.Establishing:
                    UpdateEstablishingStage(cell, soil, species);
                    break;

                case PlantLifecycle.Mature:
                    UpdateMatureStage(cell, soil, species);
                    break;

                case PlantLifecycle.Stressed:
                    UpdateStressedStage(cell, soil, species);
                    break;

                case PlantLifecycle.Dormant:
                    UpdateDormantStage(cell, soil, species);
                    break;

                case PlantLifecycle.Dead:
                    // Dead plants don't update
                    break;
            }

            // Update visual color
            cell.currentColor = species.GetColorForState(cell.healthPercent, cell.lifecycle);

            // Increment management history
            cell.ticksSinceLastMow++;
            cell.ticksSinceLastWater++;
            cell.ticksSinceLastFertilizer++;
        }

        /// <summary>
        /// Seed stage: Waiting for germination conditions
        /// </summary>
        private void UpdateSeedStage(GrassCellState cell, SoilCellState soil, GrassSpeciesData species)
        {
            // Check germination conditions
            bool soilTempOk = soil.temperatureC >= 10f && soil.temperatureC <= 30f;
            bool moistureOk = soil.moisturePercent > 40f;

            if (soilTempOk && moistureOk)
            {
                // Start germination
                cell.lifecycle = PlantLifecycle.Germinating;
                cell.ageInTicks = 0; // Reset age counter for germination tracking
            }
        }

        /// <summary>
        /// Germinating stage: Seed is sprouting
        /// </summary>
        private void UpdateGerminatingStage(GrassCellState cell, SoilCellState soil, GrassSpeciesData species)
        {
            // Check if germination period has elapsed
            int germinationTicks = species.germinationDays * ticksPerDay;

            if (cell.ageInTicks >= germinationTicks)
            {
                // Transition to establishing
                cell.lifecycle = PlantLifecycle.Establishing;
                cell.densityPercent = 10f; // Initial sparse coverage
                cell.heightMm = 5f; // Initial height
                cell.rootHealthPercent = 30f; // Weak roots initially
            }

            // Germinating seeds consume water
            soil.RemoveWater(0.5f / ticksPerDay);
        }

        /// <summary>
        /// Establishing stage: Young plant building root system
        /// </summary>
        private void UpdateEstablishingStage(GrassCellState cell, SoilCellState soil, GrassSpeciesData species)
        {
            // Establish for ~30 days
            int establishingTicks = 30 * ticksPerDay;

            // Build root health
            cell.rootHealthPercent += (70f / establishingTicks); // Grow to 100% roots

            // Slowly increase density
            cell.densityPercent += (40f / establishingTicks); // Grow to 50% density

            // Apply reduced growth
            float reducedGrowth = CalculateGrowth(cell, soil, species) * 0.5f;
            cell.heightMm += reducedGrowth;

            // Transition to mature
            if (cell.ageInTicks >= establishingTicks || cell.rootHealthPercent >= 90f)
            {
                cell.lifecycle = PlantLifecycle.Mature;
                cell.rootHealthPercent = 100f;
            }
        }

        /// <summary>
        /// Mature stage: Fully established grass, active growth
        /// </summary>
        private void UpdateMatureStage(GrassCellState cell, SoilCellState soil, GrassSpeciesData species)
        {
            // Calculate growth for this tick
            float growthMm = CalculateGrowth(cell, soil, species);
            cell.heightMm += growthMm;

            // Cap at max height
            cell.heightMm = Mathf.Min(cell.heightMm, species.maxHeightMm);

            // Gradually increase density (thickening)
            if (cell.densityPercent < 100f && growthMm > 0f)
            {
                cell.densityPercent += 0.01f; // Very slow density increase
                cell.densityPercent = Mathf.Min(cell.densityPercent, 100f);
            }

            // Consume resources
            ConsumeResources(cell, soil, species);

            // Update stress levels
            UpdateStressLevels(cell, soil, species);

            // Check health transitions
            if (cell.healthPercent < 30f)
            {
                cell.lifecycle = PlantLifecycle.Stressed;
            }

            // Check for dormancy (temperature-based)
            if (weatherSystem != null)
            {
                float airTemp = weatherSystem.GetCurrentTemperature();
                if (airTemp < species.dormancyTempC)
                {
                    cell.lifecycle = PlantLifecycle.Dormant;
                }
            }
        }

        /// <summary>
        /// Stressed stage: Plant under environmental stress
        /// </summary>
        private void UpdateStressedStage(GrassCellState cell, SoilCellState soil, GrassSpeciesData species)
        {
            // Minimal or no growth when stressed
            float stressedGrowth = CalculateGrowth(cell, soil, species) * 0.2f;
            cell.heightMm += stressedGrowth;

            // Continue consuming resources (but less)
            ConsumeResources(cell, soil, species, multiplier: 0.5f);

            // Update stress
            UpdateStressLevels(cell, soil, species);

            // Health declines faster when stressed
            if (cell.waterStress < -50f || cell.temperatureStress < -50f)
            {
                cell.healthPercent -= 0.1f; // Decline each tick
            }

            // Recovery to mature if conditions improve
            if (cell.healthPercent > 50f && cell.waterStress > -20f && cell.temperatureStress > -20f)
            {
                cell.lifecycle = PlantLifecycle.Mature;
            }

            // Death if health reaches zero
            if (cell.healthPercent <= 0f)
            {
                cell.lifecycle = PlantLifecycle.Dead;
                cell.densityPercent = 0f;
            }
        }

        /// <summary>
        /// Dormant stage: Plant hibernating (winter/drought dormancy)
        /// </summary>
        private void UpdateDormantStage(GrassCellState cell, SoilCellState soil, GrassSpeciesData species)
        {
            // No growth during dormancy
            // Minimal resource consumption
            ConsumeResources(cell, soil, species, multiplier: 0.1f);

            // Check for greenup conditions
            if (weatherSystem != null)
            {
                float airTemp = weatherSystem.GetCurrentTemperature();
                if (airTemp > species.dormancyTempC + 5f && soil.moisturePercent > 40f)
                {
                    // Greenup - return to mature
                    cell.lifecycle = PlantLifecycle.Mature;
                    cell.healthPercent = Mathf.Min(70f, cell.healthPercent + 20f); // Partial recovery
                }
            }
        }

        /// <summary>
        /// Calculate growth for one tick based on environmental factors
        /// </summary>
        private float CalculateGrowth(GrassCellState cell, SoilCellState soil, GrassSpeciesData species)
        {
            // Base growth rate (mm per day → mm per tick)
            float baseGrowthPerTick = species.baseGrowthRateMmPerDay / ticksPerDay;

            // Environmental modifiers (each returns 0.0 to 1.0)
            float tempModifier = species.GetTemperatureModifier(weatherSystem.GetCurrentTemperature());
            float waterModifier = species.GetWaterModifier(soil.moisturePercent);
            float lightModifier = species.GetLightModifier(cell.dailyLightHours);
            float nutrientModifier = CalculateNutrientModifier(soil, species);
            float healthModifier = cell.healthPercent / 100f;
            float competitionModifier = 1f - (cell.weedCompetition / 200f); // Weeds reduce growth

            // Combined growth rate
            float effectiveGrowth = baseGrowthPerTick *
                                   tempModifier *
                                   waterModifier *
                                   lightModifier *
                                   nutrientModifier *
                                   healthModifier *
                                   competitionModifier;

            return Mathf.Max(0f, effectiveGrowth);
        }

        /// <summary>
        /// Calculate nutrient availability modifier
        /// </summary>
        private float CalculateNutrientModifier(SoilCellState soil, GrassSpeciesData species)
        {
            // Simplified: average of N-P-K relative to needs
            float nFactor = Mathf.Clamp01(soil.nitrogenLevel / 50f);
            float pFactor = Mathf.Clamp01(soil.phosphorusLevel / 50f);
            float kFactor = Mathf.Clamp01(soil.potassiumLevel / 50f);

            // Nitrogen is most important (weighted average)
            float nutrientScore = (nFactor * 0.6f) + (pFactor * 0.2f) + (kFactor * 0.2f);

            return nutrientScore;
        }

        /// <summary>
        /// Consume water and nutrients from soil
        /// </summary>
        private void ConsumeResources(GrassCellState cell, SoilCellState soil, GrassSpeciesData species, float multiplier = 1f)
        {
            float densityFactor = cell.densityPercent / 100f;

            // Water consumption
            float waterPerTick = (species.waterConsumptionMmPerDay / ticksPerDay) * densityFactor * multiplier;
            soil.RemoveWater(waterPerTick);

            // Nutrient consumption
            float nPerTick = (species.nitrogenUptakePerDay / ticksPerDay) * densityFactor * multiplier;
            float pPerTick = (species.phosphorusUptakePerDay / ticksPerDay) * densityFactor * multiplier;
            float kPerTick = (species.potassiumUptakePerDay / ticksPerDay) * densityFactor * multiplier;

            soil.ConsumeNutrients(nPerTick, pPerTick, kPerTick);
        }

        /// <summary>
        /// Update stress levels based on current conditions
        /// </summary>
        private void UpdateStressLevels(GrassCellState cell, SoilCellState soil, GrassSpeciesData species)
        {
            // Water stress
            if (soil.moisturePercent < 40f)
            {
                cell.waterStress = -((40f - soil.moisturePercent) * 2.5f); // -100 at 0% moisture
            }
            else
            {
                cell.waterStress = 0f; // No water stress
            }

            // Temperature stress
            float currentTemp = weatherSystem.GetCurrentTemperature();
            if (currentTemp < species.optimalTempC.x)
            {
                float diff = species.optimalTempC.x - currentTemp;
                cell.temperatureStress = -(diff * 5f);
            }
            else if (currentTemp > species.optimalTempC.y)
            {
                float diff = currentTemp - species.optimalTempC.y;
                cell.temperatureStress = -(diff * 5f);
            }
            else
            {
                cell.temperatureStress = 0f; // No temperature stress
            }

            cell.temperatureStress = Mathf.Clamp(cell.temperatureStress, -100f, 0f);

            // Nutrient deficiency
            float avgNutrient = (soil.nitrogenLevel + soil.phosphorusLevel + soil.potassiumLevel) / 3f;
            cell.nutrientDeficiency = Mathf.Max(0f, 50f - avgNutrient);

            // Health changes based on stress
            float totalStress = Mathf.Abs(cell.waterStress) + Mathf.Abs(cell.temperatureStress) + cell.nutrientDeficiency;

            if (totalStress > 50f)
            {
                // Decline health
                cell.healthPercent -= 0.05f;
            }
            else if (totalStress < 20f)
            {
                // Recover health slowly
                cell.healthPercent += 0.02f;
            }

            cell.healthPercent = Mathf.Clamp(cell.healthPercent, 0f, 100f);
        }

        /// <summary>
        /// Reset daily tracking values for all cells
        /// </summary>
        private void ResetDailyTracking(GrassCellState[,] cells)
        {
            int width = cells.GetLength(0);
            int height = cells.GetLength(1);

            for (int x = 0; x < width; x++)
            {
                for (int y = 0; y < height; y++)
                {
                    cells[x, y].ResetDailyTracking();
                }
            }
        }

        /// <summary>
        /// Get species data by ID
        /// </summary>
        public GrassSpeciesData GetSpeciesData(string speciesId)
        {
            speciesLookup.TryGetValue(speciesId, out GrassSpeciesData species);
            return species;
        }

        /// <summary>
        /// Add a new species to the database
        /// </summary>
        public void RegisterSpecies(GrassSpeciesData species)
        {
            if (!speciesLookup.ContainsKey(species.speciesId))
            {
                availableSpecies.Add(species);
                speciesLookup.Add(species.speciesId, species);
            }
        }
    }
}
