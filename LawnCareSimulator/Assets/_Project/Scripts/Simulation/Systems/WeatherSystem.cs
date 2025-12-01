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

        [Header("Soil Temperature")]
        [SerializeField] private float soilTemperatureF = 45f;
        [SerializeField] private float soilTemperatureYesterday = 45f;

        [Header("Seasonal Variation")]
        [SerializeField] private float baseTemperature = 15f;
        [SerializeField] private float seasonalVariation = 15f;

        private int currentDayOfYear = 120; // Start in spring
        private System.Random rng = new System.Random();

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
            currentTemperatureC += RandomRange(-5f, 5f);

            // Random precipitation (10% chance of rain)
            if (rng.NextDouble() < 0.1f)
            {
                precipitationMmPerHour = RandomRange(1f, 10f);
                sunIntensityPercent = 30f; // Cloudy when raining
            }
            else
            {
                precipitationMmPerHour = 0f;
                sunIntensityPercent = RandomRange(70f, 100f);
            }
        }

        private void UpdateHourlyWeather()
        {
            // Add some hourly variation
            currentTemperatureC += RandomRange(-2f, 2f);
        }

        private float RandomRange(float min, float max)
        {
            return min + (float)rng.NextDouble() * (max - min);
        }

        public void GenerateNextDayWeather()
        {
            currentDayOfYear++;
            if (currentDayOfYear > 365) currentDayOfYear = 1;

            GenerateWeather();
            UpdateSoilTemperature();
            Debug.Log($"Day {currentDayOfYear}: {currentTemperatureC:F1}°C, Precip: {precipitationMmPerHour:F1}mm/h, Soil: {soilTemperatureF:F1}°F");
        }

        /// <summary>
        /// Update soil temperature (lags behind air temp and changes slowly)
        /// </summary>
        private void UpdateSoilTemperature()
        {
            // Store yesterday's soil temp
            soilTemperatureYesterday = soilTemperatureF;

            // Convert air temp to Fahrenheit
            float airTemperatureF = (currentTemperatureC * 9f / 5f) + 32f;

            // Soil temp offset varies by season (approximation based on month)
            int month = GetMonthFromDayOfYear(currentDayOfYear);
            float seasonalOffset = -5f; // Spring: soil cooler than air

            if (month >= 6 && month <= 8) // Summer
                seasonalOffset = 0f; // Soil matches air in summer
            else if (month >= 9 && month <= 11) // Fall
                seasonalOffset = 2f; // Soil warmer than air in fall (retains heat)

            // Soil lags behind air temp and changes slowly due to thermal mass
            float soilTempChangeRate = 0.15f; // Soil approaches air temp by 15% per day
            float targetSoilTemp = airTemperatureF + seasonalOffset;
            soilTemperatureF = Mathf.Lerp(soilTemperatureF, targetSoilTemp, soilTempChangeRate);

            // Clamp to realistic range
            soilTemperatureF = Mathf.Clamp(soilTemperatureF, 32f, 95f);
        }

        /// <summary>
        /// Simple approximation to get month from day of year
        /// </summary>
        private int GetMonthFromDayOfYear(int dayOfYear)
        {
            if (dayOfYear <= 31) return 1;
            if (dayOfYear <= 59) return 2;
            if (dayOfYear <= 90) return 3;
            if (dayOfYear <= 120) return 4;
            if (dayOfYear <= 151) return 5;
            if (dayOfYear <= 181) return 6;
            if (dayOfYear <= 212) return 7;
            if (dayOfYear <= 243) return 8;
            if (dayOfYear <= 273) return 9;
            if (dayOfYear <= 304) return 10;
            if (dayOfYear <= 334) return 11;
            return 12;
        }

        // Public getters
        public float GetCurrentTemperature() => currentTemperatureC;
        public float GetPrecipitation() => precipitationMmPerHour;
        public float GetSunIntensity() => sunIntensityPercent;
        public float GetSoilTemperatureFahrenheit() => soilTemperatureF;
        public float GetSoilTemperatureYesterday() => soilTemperatureYesterday;
    }
}
