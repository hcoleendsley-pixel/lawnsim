using UnityEngine;

namespace LawnCareSimulator.Simulation
{
    /// <summary>
    /// Manages weather conditions: temperature, precipitation, sunlight.
    /// Generates procedural weather patterns based on season.
    /// </summary>
    public class WeatherSystem : MonoBehaviour
    {
        [Header("Current Conditions")]
        [SerializeField] private float currentTemperatureC = 20f;
        [SerializeField] private float precipitationMmPerHour = 0f;
        [SerializeField] private float sunIntensityPercent = 80f;

        [Header("Seasonal Variation")]
        [SerializeField] private float baseTemperature = 15f;
        [SerializeField] private float seasonalVariation = 15f;

        private int currentDayOfYear = 120; // Start in spring

        public void Initialize()
        {
            Debug.Log("✓ Weather System initialized");
            GenerateWeather();
        }

        public void UpdateTick(int currentTick)
        {
            // Update weather every game-hour (4 ticks)
            if (currentTick % 4 == 0)
            {
                UpdateHourlyWeather();
            }
        }

        /// <summary>
        /// Generate weather for current conditions
        /// </summary>
        private void GenerateWeather()
        {
            // Simple temperature model: base + seasonal variation
            float seasonFactor = Mathf.Sin((currentDayOfYear - 80f) * 2f * Mathf.PI / 365f);
            currentTemperatureC = baseTemperature + (seasonalVariation * seasonFactor);

            // Random daily variation
            currentTemperatureC += Random.Range(-5f, 5f);

            // Random precipitation (10% chance of rain)
            if (Random.value < 0.1f)
            {
                precipitationMmPerHour = Random.Range(1f, 10f);
                sunIntensityPercent = 30f; // Cloudy when raining
            }
            else
            {
                precipitationMmPerHour = 0f;
                sunIntensityPercent = Random.Range(70f, 100f);
            }
        }

        private void UpdateHourlyWeather()
        {
            // Add some hourly variation
            currentTemperatureC += Random.Range(-2f, 2f);
        }

        public void GenerateNextDayWeather()
        {
            currentDayOfYear++;
            if (currentDayOfYear > 365) currentDayOfYear = 1;

            GenerateWeather();
            Debug.Log($"Day {currentDayOfYear}: {currentTemperatureC:F1}°C, Precip: {precipitationMmPerHour:F1}mm/h");
        }

        // Public getters
        public float GetCurrentTemperature() => currentTemperatureC;
        public float GetPrecipitation() => precipitationMmPerHour;
        public float GetSunIntensity() => sunIntensityPercent;
    }
}
