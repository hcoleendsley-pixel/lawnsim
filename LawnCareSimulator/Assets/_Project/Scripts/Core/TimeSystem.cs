using System;
using UnityEngine;
using UnityEngine.Events;

namespace LawnCareSimulator.Core
{
    /// <summary>
    /// Manages game time, tick-based simulation, and time-lapse functionality.
    /// Each tick represents 15 minutes of game time (96 ticks per day).
    /// </summary>
    public class TimeSystem : MonoBehaviour
    {
        [Header("Time Configuration")]
        [Tooltip("Ticks per day (96 = 15-minute ticks)")]
        [SerializeField] private int ticksPerDay = 96;

        [Tooltip("Real seconds per tick at 1x speed")]
        [SerializeField] private float secondsPerTick = 0.5f;

        [Header("Starting Date")]
        [SerializeField] private int startYear = 2024;
        [SerializeField] private int startMonth = 4; // April
        [SerializeField] private int startDay = 1;

        [Header("Time Control")]
        [Tooltip("Current time speed multiplier")]
        [SerializeField] private int speedMultiplier = 1;

        [Tooltip("Maximum speed multiplier")]
        [SerializeField] private int maxSpeed = 1000;

        [Tooltip("Is time currently paused?")]
        [SerializeField] private bool isPaused = false;

        [Header("Time-Lapse")]
        [SerializeField] private bool timeLapseActive = false;
        [SerializeField] private int timeLapseTargetTick = 0;

        // Current state
        private int currentTick = 0;
        private float tickAccumulator = 0f;

        // Derived values
        private GameDate currentDate;

        [Header("Events")]
        public UnityEvent<int> OnTick = new UnityEvent<int>();
        public UnityEvent<int> OnHourPassed = new UnityEvent<int>();
        public UnityEvent<int> OnDayPassed = new UnityEvent<int>();
        public UnityEvent<int, int> OnMonthPassed = new UnityEvent<int, int>();
        public UnityEvent<int> OnYearPassed = new UnityEvent<int>();
        public UnityEvent OnTimeLapseComplete = new UnityEvent();

        // Properties
        public int CurrentTick => currentTick;
        public GameDate CurrentDate => currentDate;
        public int SpeedMultiplier => speedMultiplier;
        public bool IsPaused => isPaused;
        public bool IsTimeLapseActive => timeLapseActive;
        public int TicksPerDay => ticksPerDay;

        private void Awake()
        {
            // Initialize starting date
            currentDate = new GameDate(startYear, startMonth, startDay, 0, 0);
        }

        private void Update()
        {
            if (isPaused) return;

            // Accumulate time
            tickAccumulator += Time.deltaTime * speedMultiplier;

            // Process ticks
            while (tickAccumulator >= secondsPerTick)
            {
                tickAccumulator -= secondsPerTick;
                ProcessTick();

                // Check time-lapse completion
                if (timeLapseActive && currentTick >= timeLapseTargetTick)
                {
                    StopTimeLapse();
                }
            }
        }

        /// <summary>
        /// Process one simulation tick
        /// </summary>
        private void ProcessTick()
        {
            currentTick++;

            // Update date
            AdvanceDate();

            // Fire tick event
            OnTick?.Invoke(currentTick);

            // Check for hour boundaries (every 4 ticks = 1 hour)
            if (currentTick % 4 == 0)
            {
                OnHourPassed?.Invoke(currentDate.Hour);
            }

            // Check for day boundaries
            if (currentTick % ticksPerDay == 0)
            {
                OnDayPassed?.Invoke(currentDate.DayOfYear);
            }
        }

        /// <summary>
        /// Advance the game date by one tick (15 minutes)
        /// </summary>
        private void AdvanceDate()
        {
            currentDate.Minute += 15;

            if (currentDate.Minute >= 60)
            {
                currentDate.Minute = 0;
                currentDate.Hour++;

                if (currentDate.Hour >= 24)
                {
                    currentDate.Hour = 0;
                    currentDate.Day++;

                    // Check for month rollover
                    int daysInMonth = DateTime.DaysInMonth(currentDate.Year, currentDate.Month);
                    if (currentDate.Day > daysInMonth)
                    {
                        currentDate.Day = 1;
                        int previousMonth = currentDate.Month;
                        currentDate.Month++;

                        if (currentDate.Month > 12)
                        {
                            currentDate.Month = 1;
                            currentDate.Year++;
                            OnYearPassed?.Invoke(currentDate.Year);
                        }

                        OnMonthPassed?.Invoke(previousMonth, currentDate.Month);
                    }

                    // Recalculate day of year
                    currentDate.UpdateDayOfYear();
                }
            }
        }

        /// <summary>
        /// Pause the simulation
        /// </summary>
        public void Pause()
        {
            isPaused = true;
        }

        /// <summary>
        /// Resume the simulation
        /// </summary>
        public void Resume()
        {
            isPaused = false;
        }

        /// <summary>
        /// Toggle pause state
        /// </summary>
        public void TogglePause()
        {
            isPaused = !isPaused;
        }

        /// <summary>
        /// Set simulation speed multiplier
        /// </summary>
        public void SetSpeed(int multiplier)
        {
            speedMultiplier = Mathf.Clamp(multiplier, 1, maxSpeed);
        }

        /// <summary>
        /// Start a time-lapse fast-forward
        /// </summary>
        public void StartTimeLapse(int durationDays)
        {
            // Hybrid approach check
            if (durationDays > 3)
            {
                var controller = GetComponent<TimeLapseController>();
                if (controller != null)
                {
                    controller.StartBackgroundTimeLapse(durationDays);
                    return;
                }
            }

            int ticksToAdvance = durationDays * ticksPerDay;
            timeLapseTargetTick = currentTick + ticksToAdvance;
            timeLapseActive = true;

            // Determine appropriate speed based on duration
            if (durationDays <= 3)
            {
                SetSpeed(200); // Real-time fast simulation
            }
            else
            {
                SetSpeed(500); // Very fast for long durations (fallback)
            }

            Debug.Log($"Time-lapse started: {durationDays} days ({ticksToAdvance} ticks)");
        }

        /// <summary>
        /// Stop time-lapse and return to normal speed
        /// </summary>
        public void StopTimeLapse()
        {
            timeLapseActive = false;
            SetSpeed(1);
            OnTimeLapseComplete?.Invoke();

            Debug.Log($"Time-lapse complete. Current date: {currentDate}");
        }

        /// <summary>
        /// Cancel time-lapse mid-execution
        /// </summary>
        public void CancelTimeLapse()
        {
            if (timeLapseActive)
            {
                StopTimeLapse();
                Debug.Log("Time-lapse cancelled by user");
            }
        }

        /// <summary>
        /// Get progress of current time-lapse (0-1)
        /// </summary>
        public float GetTimeLapseProgress()
        {
            if (!timeLapseActive) return 0f;

            int startTick = timeLapseTargetTick - (int)((timeLapseTargetTick - currentTick) / speedMultiplier);
            float progress = (float)(currentTick - startTick) / (timeLapseTargetTick - startTick);
            return Mathf.Clamp01(progress);
        }

        /// <summary>
        /// Skip to a specific date (for testing or scenarios)
        /// </summary>
        public void SkipToDate(GameDate targetDate)
        {
            currentDate = targetDate;
            currentTick = CalculateTickFromDate(targetDate);
            Debug.Log($"Skipped to: {currentDate}");
        }

        /// <summary>
        /// Calculate tick number from a date
        /// </summary>
        private int CalculateTickFromDate(GameDate date)
        {
            // Simplified calculation - assumes starting from year start
            int daysSinceStart = date.DayOfYear;
            int hours = date.Hour;
            int minutes = date.Minute;

            int totalTicks = (daysSinceStart * ticksPerDay) +
                           (hours * 4) +  // 4 ticks per hour
                           (minutes / 15); // 1 tick per 15 minutes

            return totalTicks;
        }

        /// <summary>
        /// Get current time of day as hours (0-24)
        /// </summary>
        public float GetTimeOfDayHours()
        {
            return currentDate.Hour + (currentDate.Minute / 60f);
        }

        /// <summary>
        /// Get current season
        /// </summary>
        public Season GetCurrentSeason()
        {
            int month = currentDate.Month;

            if (month >= 3 && month <= 5) return Season.Spring;
            if (month >= 6 && month <= 8) return Season.Summer;
            if (month >= 9 && month <= 11) return Season.Fall;
            return Season.Winter;
        }

        /// <summary>
        /// Debug info
        /// </summary>
        public string GetDebugInfo()
        {
            return $"Tick: {currentTick} | Date: {currentDate} | Speed: {speedMultiplier}x | Paused: {isPaused}";
        }
    }

    /// <summary>
    /// Represents a game date and time
    /// </summary>
    [Serializable]
    public class GameDate
    {
        public int Year;
        public int Month;        // 1-12
        public int Day;          // 1-31
        public int Hour;         // 0-23
        public int Minute;       // 0-59

        [NonSerialized]
        public int DayOfYear;    // 1-365

        public GameDate(int year, int month, int day, int hour, int minute)
        {
            Year = year;
            Month = month;
            Day = day;
            Hour = hour;
            Minute = minute;
            UpdateDayOfYear();
        }

        public void UpdateDayOfYear()
        {
            DateTime dt = new DateTime(Year, Month, Day);
            DayOfYear = dt.DayOfYear;
        }

        public override string ToString()
        {
            return $"{Month}/{Day}/{Year} {Hour:D2}:{Minute:D2}";
        }

        public string ToLongString()
        {
            string[] monthNames = { "", "January", "February", "March", "April", "May", "June",
                                  "July", "August", "September", "October", "November", "December" };
            return $"{monthNames[Month]} {Day}, {Year} - {Hour:D2}:{Minute:D2}";
        }
    }

    /// <summary>
    /// Season enum
    /// </summary>
    public enum Season
    {
        Spring,
        Summer,
        Fall,
        Winter
    }
}
