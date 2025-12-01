using UnityEngine;
using LawnCareSimulator.Simulation;

namespace LawnCareSimulator.Testing
{
    /// <summary>
    /// Test controls for manually triggering weed-related actions.
    /// Press keyboard keys to apply herbicides and check weed stats.
    /// </summary>
    public class WeedTestControls : MonoBehaviour
    {
        private WeedSystem weedSystem;
        private WeatherSystem weatherSystem;

        void Start()
        {
            weedSystem = FindObjectOfType<WeedSystem>();
            weatherSystem = FindObjectOfType<WeatherSystem>();

            if (weedSystem == null)
            {
                Debug.LogWarning("WeedTestControls: WeedSystem not found in scene!");
            }

            if (weatherSystem == null)
            {
                Debug.LogWarning("WeedTestControls: WeatherSystem not found in scene!");
            }

            Debug.Log("=== Weed Test Controls Active ===");
            Debug.Log("P - Apply Preemergent Herbicide (Broadcast)");
            Debug.Log("O - Apply Postemergent Herbicide (Broadcast)");
            Debug.Log("I - Check Weed Infestation Stats");
            Debug.Log("T - Check Current Soil Temperature");
            Debug.Log("================================");
        }

        void Update()
        {
            if (weedSystem == null) return;

            // Press P to apply preemergent (spring prevention)
            if (Input.GetKeyDown(KeyCode.P))
            {
                weedSystem.ApplyPreemergentBroadcast();
                Debug.Log("<color=green>[TEST] Applied preemergent herbicide to entire lawn</color>");
            }

            // Press O to apply postemergent (kill existing weeds)
            if (Input.GetKeyDown(KeyCode.O))
            {
                weedSystem.ApplyPostemergentBroadcast();
                Debug.Log("<color=yellow>[TEST] Applied postemergent herbicide to infested areas</color>");
            }

            // Press I to check infestation level
            if (Input.GetKeyDown(KeyCode.I))
            {
                float avgDensity = weedSystem.GetAverageWeedDensity();
                int infestedCells = weedSystem.GetInfestedCellCount();
                float preemergentCoverage = weedSystem.GetPreemergentCoveragePercent();

                Debug.Log("=== WEED STATISTICS ===");
                Debug.Log($"Average Density: {avgDensity:P1} (0% = no weeds, 100% = complete infestation)");
                Debug.Log($"Infested Cells: {infestedCells}");
                Debug.Log($"Preemergent Coverage: {preemergentCoverage:F1}%");
                Debug.Log("======================");
            }

            // Press T to check soil temperature
            if (Input.GetKeyDown(KeyCode.T) && weatherSystem != null)
            {
                float soilTemp = weatherSystem.GetSoilTemperatureFahrenheit();
                float airTemp = weatherSystem.GetCurrentTemperature();
                float airTempF = (airTemp * 9f / 5f) + 32f;

                Debug.Log("=== TEMPERATURE ===");
                Debug.Log($"Soil Temperature: {soilTemp:F1}°F");
                Debug.Log($"Air Temperature: {airTempF:F1}°F ({airTemp:F1}°C)");
                Debug.Log($"Crabgrass germinates when soil reaches 55°F for 3+ days");
                Debug.Log("==================");
            }
        }
    }
}
