using UnityEngine;
using LawnCareSimulator.Core;

namespace LawnCareSimulator.Simulation
{
    /// <summary>
    /// Manages sun position and shadow calculations.
    /// Tracks daily light accumulation for grass cells.
    /// </summary>
    public class LightingSystem : MonoBehaviour
    {
        [Header("Sun Properties")]
        [SerializeField] private Light sunLight;
        [SerializeField] private float latitude = 40f; // Default: mid-US

        private Vector3 currentSunDirection;

        public void Initialize()
        {
            if (sunLight == null)
            {
                sunLight = FindObjectOfType<Light>();
            }

            Debug.Log("✓ Lighting System initialized");
        }

        /// <summary>
        /// Update sun position based on time of day
        /// </summary>
        public void UpdateSunPosition(GameDate date, float hourOfDay)
        {
            // Simplified sun position calculation
            // In full implementation, use astronomical formulas

            // Sun moves across sky (0-24 hours)
            float sunAngle = (hourOfDay / 24f) * 360f - 90f; // -90 to 270 degrees

            // Elevation based on time of day (peaks at noon)
            float elevation = Mathf.Sin((hourOfDay - 6f) / 12f * Mathf.PI) * 60f;

            if (sunLight != null)
            {
                sunLight.transform.rotation = Quaternion.Euler(elevation, sunAngle, 0f);
            }

            currentSunDirection = sunLight != null ? sunLight.transform.forward : Vector3.down;

            // TODO: Calculate shadow map from trees
            // TODO: Update grass cell daily light accumulation
        }

        public Vector3 GetSunDirection() => currentSunDirection;
    }
}
