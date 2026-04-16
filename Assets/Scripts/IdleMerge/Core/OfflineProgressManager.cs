using System;
using System.Globalization;
using UnityEngine;
using IdleMerge.Config;
using IdleMerge.Systems;

namespace IdleMerge.Core
{
    public class OfflineProgressManager : MonoBehaviour
    {
        public static OfflineProgressManager Instance { get; private set; }

        private GameBalanceConfig _config;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
        }

        public void Initialize(GameBalanceConfig config)
        {
            _config = config;
        }

        public OfflinePayload CalculateOfflineProgress(string lastSaveTimeStr, double incomePerSecond)
        {
            if (string.IsNullOrEmpty(lastSaveTimeStr))
                return new OfflinePayload(0, 0);

            if (!DateTime.TryParse(lastSaveTimeStr, null,
                    DateTimeStyles.RoundtripKind, out DateTime lastSave))
                return new OfflinePayload(0, 0);

            double secondsAway = (DateTime.UtcNow - lastSave).TotalSeconds;
            secondsAway = Math.Max(0, secondsAway);

            float maxSeconds = (_config != null ? _config.offlineMaxHours : 8f) * 3600f;
            secondsAway = Math.Min(secondsAway, maxSeconds);

            double offlineMult = UpgradeSystem.Instance?.GetOfflineMultiplier() ?? 1.0;
            double pointsEarned = incomePerSecond * secondsAway * offlineMult;

            return new OfflinePayload(pointsEarned, secondsAway / 3600.0);
        }
    }
}