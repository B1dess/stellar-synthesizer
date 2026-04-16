using System;
using UnityEngine;
using IdleMerge.Config;
using IdleMerge.Core;
using IdleMerge.Field;
using IdleMerge.Persistence;

namespace IdleMerge.Systems
{
    public class PrestigeSystem : MonoBehaviour
    {
        public static PrestigeSystem Instance { get; private set; }

        private PrestigeConfig _config;

        public int PrestigeCount { get; private set; }

        public static event Action OnPrestigePerformed;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
        }

        public void Initialize(PrestigeConfig config)
        {
            _config = config;
        }

        public bool CanPrestige()
        {
            if (_config == null) return false;
            var stats = StatsTracker.Instance;
            if (stats == null) return false;
            return stats.TotalPointsEarnedSinceLastPrestige >= _config.pointsRequiredForPrestige;
        }

        public double GetPrestigeMultiplier() => _config?.GetPrestigeMultiplier(PrestigeCount) ?? 1.0;
        public double GetNextPrestigeMultiplier() => _config?.GetPrestigeMultiplier(PrestigeCount + 1) ?? 1.0;

        public double PrestigeThreshold => _config?.pointsRequiredForPrestige ?? double.MaxValue;

        public void ForcePrestige() => PerformPrestige(force: true);

        public void PerformPrestige(bool force = false)
        {
            if (!force && !CanPrestige()) return;

            PrestigeCount++;
            StatsTracker.Instance?.OnPrestige();

            double startingPoints = GameManager.Instance != null
                ? GameManager.Instance.StartingPoints
                : 10;
            double retained = PointsManager.Instance.Points * (_config?.pointsRetainFraction ?? 0.0);
            PointsManager.Instance.SetPoints(retained > startingPoints ? retained : startingPoints);

            FieldManager.Instance?.ClearAll();
            GeneratorSystem.Instance?.ClearAll();
            UpgradeSystem.Instance?.LoadFrom(null);

            GeneratorSystem.Instance?.RecalculateIncome();

            StatsTracker.Instance?.ResetPointsEarnedSinceLastPrestige();

            OnPrestigePerformed?.Invoke();
        }
        

        public void ResetAll()
        {
            PrestigeCount = 0;
            OnPrestigePerformed?.Invoke();
        }

        public void LoadFrom(PrestigeSaveData data)
        {
            PrestigeCount = data.prestigeCount;
        }

        public PrestigeSaveData ToSaveData() => new()
        {
            prestigeCount = PrestigeCount
        };
    }
}