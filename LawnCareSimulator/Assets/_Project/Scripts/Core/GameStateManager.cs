using UnityEngine;
using UnityEngine.Events;

namespace LawnCareSimulator.Core
{
    /// <summary>
    /// Manages game state including pause, player stats (money, reputation), and economy.
    /// Uses the Singleton pattern to ensure only one instance exists.
    /// Renamed from GameManager to avoid conflict with existing GameManager.
    /// </summary>
    public class GameStateManager : MonoBehaviour
    {
        // Singleton instance - accessible from anywhere via GameStateManager.Instance
        public static GameStateManager Instance { get; private set; }

        [Header("Game State")]
        [SerializeField] private bool isPaused = false;
        [SerializeField] private bool isGameOver = false;

        [Header("Player Stats")]
        [SerializeField] private float playerMoney = 500f;
        [SerializeField] private int reputation = 50; // 0-100 scale
        [SerializeField] private int jobsCompleted = 0;

        [Header("Difficulty Settings")]
        [SerializeField] private float weedGrowthMultiplier = 1f;
        [SerializeField] private float grassGrowthMultiplier = 1f;
        [SerializeField] private float weatherIntensityMultiplier = 1f;

        // Events that other scripts can subscribe to
        public UnityEvent OnGamePaused;
        public UnityEvent OnGameResumed;
        public UnityEvent<float> OnMoneyChanged;
        public UnityEvent<int> OnReputationChanged;

        // Public properties for reading game state
        public bool IsPaused => isPaused;
        public bool IsGameOver => isGameOver;
        public float PlayerMoney => playerMoney;
        public int Reputation => reputation;
        public int JobsCompleted => jobsCompleted;
        public float WeedGrowthMultiplier => weedGrowthMultiplier;
        public float GrassGrowthMultiplier => grassGrowthMultiplier;
        public float WeatherIntensityMultiplier => weatherIntensityMultiplier;

        private void Awake()
        {
            // Singleton pattern implementation
            if (Instance != null && Instance != this)
            {
                Debug.LogWarning("Multiple GameStateManager instances detected. Destroying duplicate.");
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject); // Persist across scene loads

            // Initialize events if null
            OnGamePaused ??= new UnityEvent();
            OnGameResumed ??= new UnityEvent();
            OnMoneyChanged ??= new UnityEvent<float>();
            OnReputationChanged ??= new UnityEvent<int>();
        }

        private void Start()
        {
            // Ensure time is running at start
            Time.timeScale = 1f;
        }

        private void Update()
        {
            // Check for pause input (Escape key)
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                TogglePause();
            }
        }

        /// <summary>
        /// Toggle between paused and playing states
        /// </summary>
        public void TogglePause()
        {
            if (isPaused)
                ResumeGame();
            else
                PauseGame();
        }

        /// <summary>
        /// Pause the game - stops time and enables cursor
        /// </summary>
        public void PauseGame()
        {
            isPaused = true;
            Time.timeScale = 0f;

            // Show cursor for menu interaction
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;

            OnGamePaused?.Invoke();
            Debug.Log("Game Paused");
        }

        /// <summary>
        /// Resume the game - restarts time and locks cursor
        /// </summary>
        public void ResumeGame()
        {
            isPaused = false;
            Time.timeScale = 1f;

            // Lock cursor for first-person control
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;

            OnGameResumed?.Invoke();
            Debug.Log("Game Resumed");
        }

        /// <summary>
        /// Add or subtract money from player's account
        /// </summary>
        /// <param name="amount">Positive to add, negative to subtract</param>
        /// <returns>True if transaction successful, false if insufficient funds</returns>
        public bool ModifyMoney(float amount)
        {
            float newAmount = playerMoney + amount;

            // Prevent going into debt (unless you want to allow that)
            if (newAmount < 0)
            {
                Debug.Log("Insufficient funds!");
                return false;
            }

            playerMoney = newAmount;
            OnMoneyChanged?.Invoke(playerMoney);
            Debug.Log($"Money changed by {amount:C2}. New balance: {playerMoney:C2}");
            return true;
        }

        /// <summary>
        /// Modify player reputation
        /// </summary>
        /// <param name="amount">Amount to add (can be negative)</param>
        public void ModifyReputation(int amount)
        {
            reputation = Mathf.Clamp(reputation + amount, 0, 100);
            OnReputationChanged?.Invoke(reputation);
            Debug.Log($"Reputation changed by {amount}. New reputation: {reputation}");
        }

        /// <summary>
        /// Mark a job as completed
        /// </summary>
        /// <param name="payment">Payment received for the job</param>
        /// <param name="reputationGain">Reputation points earned</param>
        public void CompleteJob(float payment, int reputationGain)
        {
            jobsCompleted++;
            ModifyMoney(payment);
            ModifyReputation(reputationGain);
            Debug.Log($"Job #{jobsCompleted} completed! Payment: {payment:C2}");
        }

        /// <summary>
        /// Set game difficulty modifiers
        /// </summary>
        public void SetDifficulty(float weedMult, float grassMult, float weatherMult)
        {
            weedGrowthMultiplier = Mathf.Clamp(weedMult, 0.5f, 2f);
            grassGrowthMultiplier = Mathf.Clamp(grassMult, 0.5f, 2f);
            weatherIntensityMultiplier = Mathf.Clamp(weatherMult, 0.5f, 2f);
        }

        /// <summary>
        /// End the game (for game over scenarios)
        /// </summary>
        public void GameOver(string reason)
        {
            isGameOver = true;
            PauseGame();
            Debug.Log($"Game Over: {reason}");
        }

        private void OnDestroy()
        {
            // Clean up singleton reference
            if (Instance == this)
            {
                Instance = null;
            }
        }
    }
}
