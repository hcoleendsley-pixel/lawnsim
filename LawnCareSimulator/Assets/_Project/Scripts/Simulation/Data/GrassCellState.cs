using System;
using UnityEngine;

namespace LawnCareSimulator.Simulation
{
    /// <summary>
    /// Tracks weed infestation state for a grass cell (primarily crabgrass).
    /// </summary>
    [Serializable]
    public class WeedState
    {
        // Crabgrass tracking
        public float crabgrassDensity;           // 0-1, plants per sq ft normalized
        public int daysAboveGerminationTemp;     // Consecutive warm days
        public bool hasGerminated;
        public float weedBiomass;                // Growth accumulator
        public int daysOld;                      // Age of infestation

        // Herbicide protection
        public bool hasPreemergentProtection;
        public float preemergentEffectiveness;   // 0-1, degrades over time
        public int daysPreemergentApplied;       // For residual tracking
        public int preemergentDuration;          // Days of protection (90-120)

        public WeedState()
        {
            crabgrassDensity = 0f;
            daysAboveGerminationTemp = 0;
            hasGerminated = false;
            weedBiomass = 0f;
            daysOld = 0;

            hasPreemergentProtection = false;
            preemergentEffectiveness = 0f;
            daysPreemergentApplied = 0;
            preemergentDuration = 0;
        }
    }

    /// <summary>
    /// Represents the complete state of a single grass cell in the lawn grid.
    /// Each cell simulates an individual grass plant with growth, health, and resource tracking.
    /// </summary>
    [Serializable]
    public class GrassCellState
    {
        [Header("Identity")]
        public int x;                           // Grid X position
        public int y;                           // Grid Y position
        public string speciesId;                // e.g., "kentucky_bluegrass"

        [Header("Lifecycle")]
        public PlantLifecycle lifecycle;        // Current lifecycle stage
        public int ageInTicks;                  // Time since planting

        [Header("Physical Properties")]
        public float heightMm;                  // Current blade height (millimeters)
        public float densityPercent;            // Coverage of cell (0-100%)
        public float rootHealthPercent;         // Root system health (0-100%)

        [Header("Health")]
        public float healthPercent;             // Overall health (0-100%)

        [Header("Resource Tracking")]
        public float dailyLightHours;           // Accumulated light today
        public float waterStress;               // -100 (drought) to 0 (optimal)
        public float temperatureStress;         // -100 (extreme) to 0 (optimal)
        public float nutrientDeficiency;        // 0 (sufficient) to 100 (starving)

        [Header("Competition & Disease")]
        public float weedCompetition;           // 0-100 (from neighboring weeds)
        public float diseaseLevel;              // 0-100 (future feature)

        [Header("Weed State")]
        public WeedState weedState;             // Weed infestation tracking

        [Header("Management History")]
        public int ticksSinceLastMow;
        public int ticksSinceLastWater;
        public int ticksSinceLastFertilizer;

        [Header("Visual Cache")]
        public Color currentColor;              // Cached color for rendering

        // Constructor
        public GrassCellState(int gridX, int gridY, string species)
        {
            x = gridX;
            y = gridY;
            speciesId = species;
            lifecycle = PlantLifecycle.Seed;
            ageInTicks = 0;
            heightMm = 0f;
            densityPercent = 0f;
            rootHealthPercent = 50f;
            healthPercent = 100f;
            dailyLightHours = 0f;
            waterStress = 0f;
            temperatureStress = 0f;
            nutrientDeficiency = 0f;
            weedCompetition = 0f;
            diseaseLevel = 0f;
            weedState = new WeedState();
            ticksSinceLastMow = 0;
            ticksSinceLastWater = 0;
            ticksSinceLastFertilizer = 0;
            currentColor = Color.green;
        }

        /// <summary>
        /// Reset daily accumulated values (call at end of day)
        /// </summary>
        public void ResetDailyTracking()
        {
            dailyLightHours = 0f;
        }

        /// <summary>
        /// Get world position of this cell (for rendering)
        /// </summary>
        public Vector3 GetWorldPosition(float cellSizeMeters)
        {
            return new Vector3(x * cellSizeMeters, 0f, y * cellSizeMeters);
        }

        /// <summary>
        /// Calculate age in days
        /// </summary>
        public int GetAgeInDays(int ticksPerDay = 96)
        {
            return ageInTicks / ticksPerDay;
        }

        /// <summary>
        /// Check if grass is alive
        /// </summary>
        public bool IsAlive()
        {
            return lifecycle != PlantLifecycle.Dead && healthPercent > 0f;
        }

        /// <summary>
        /// Check if grass is actively growing
        /// </summary>
        public bool IsGrowing()
        {
            return lifecycle == PlantLifecycle.Mature && healthPercent > 30f;
        }
    }

    /// <summary>
    /// Lifecycle stages of a grass plant
    /// </summary>
    public enum PlantLifecycle
    {
        Seed,           // Not yet germinated
        Germinating,    // Germination in progress
        Establishing,   // Young plant, building roots
        Mature,         // Fully established, active growth
        Stressed,       // Under stress, reduced function
        Dormant,        // Dormant due to temperature/drought
        Dead            // Plant has died
    }
}
