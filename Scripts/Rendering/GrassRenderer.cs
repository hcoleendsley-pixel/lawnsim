using UnityEngine;
using LawnCareSimulator.Simulation;

namespace LawnCareSimulator.Rendering
{
    /// <summary>
    /// Renders grass cells visually.
    /// Placeholder for future instanced mesh rendering.
    /// </summary>
    public class GrassRenderer : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private LawnGrid lawnGrid;

        public void UpdateVisuals()
        {
            // TODO: Implement grass rendering
            // For now, use simple cubes or sprites
        }
    }
}
