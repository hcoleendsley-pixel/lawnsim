using UnityEngine;

namespace LawnCareSimulator.Core
{
    /// <summary>
    /// Manages game save/load functionality.
    /// Placeholder for future save system.
    /// </summary>
    public class SaveManager : MonoBehaviour
    {
        public void SaveGame(string saveName)
        {
            Debug.Log($"Saving game: {saveName}");
            // TODO: Implement save functionality
        }

        public void LoadGame(string saveName)
        {
            Debug.Log($"Loading game: {saveName}");
            // TODO: Implement load functionality
        }

        public void AutoSave()
        {
            Debug.Log("Auto-saving...");
            SaveGame("autosave");
        }
    }
}
