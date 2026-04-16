using UnityEngine;
using IdleMerge.Persistence;

namespace IdleMerge.Systems
{
    public class StatsTracker : MonoBehaviour
    {
        public static StatsTracker Instance { get; private set; }

        public double TotalPointsEarned { get; private set; }
        
        public double TotalPointsEarnedSinceLastPrestige { get; private set; }
        
        public bool PrestigeProgressTracked { get; private set; }

        public int GeneratorsBought { get; private set; }
        public int MergeCount { get; private set; }
        public int UpgradesBought { get; private set; }
        public int PrestigeCount { get; private set; }
        public double TotalPlayTimeSeconds { get; private set; }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
        }

        private void Update()
        {
            TotalPlayTimeSeconds += Time.deltaTime;
        }

        public void OnPointsEarned(double amount)
        {
            if (amount <= 0) return;
            TotalPointsEarned += amount;
            TotalPointsEarnedSinceLastPrestige += amount;
        }
        
        public void ResetPointsEarnedSinceLastPrestige()
        {
            TotalPointsEarnedSinceLastPrestige = 0;
            PrestigeProgressTracked = true;
        }
        
        public void ApplyLegacyPrestigeProgressIfNeeded(double threshold)
        {
            if (PrestigeProgressTracked) return;
            if (TotalPointsEarned > 0 && threshold > 0)
                TotalPointsEarnedSinceLastPrestige = System.Math.Min(TotalPointsEarned, threshold);
            PrestigeProgressTracked = true;
        }

        public void OnGeneratorBought() => GeneratorsBought++;
        public void OnMerge() => MergeCount++;
        public void OnUpgradeBought() => UpgradesBought++;
        public void OnPrestige() => PrestigeCount++;

        public void ResetAll()
        {
            TotalPointsEarned = 0;
            TotalPointsEarnedSinceLastPrestige = 0;
            PrestigeProgressTracked = true;
            GeneratorsBought = 0;
            MergeCount = 0;
            UpgradesBought = 0;
            PrestigeCount = 0;
            TotalPlayTimeSeconds = 0;
        }

        public void LoadFrom(StatsSaveData data)
        {
            TotalPointsEarned = data.totalPointsEarned;
            TotalPointsEarnedSinceLastPrestige = data.totalPointsEarnedSinceLastPrestige;
            PrestigeProgressTracked = data.prestigeProgressTracked;
            GeneratorsBought = data.generatorsBought;
            MergeCount = data.mergeCount;
            UpgradesBought = data.upgradesBought;
            PrestigeCount = data.prestigeCount;
            TotalPlayTimeSeconds = data.totalPlayTimeSeconds;
        }

        public StatsSaveData ToSaveData() => new()
        {
            totalPointsEarned = TotalPointsEarned,
            totalPointsEarnedSinceLastPrestige = TotalPointsEarnedSinceLastPrestige,
            prestigeProgressTracked = true,
            generatorsBought = GeneratorsBought,
            mergeCount = MergeCount,
            upgradesBought = UpgradesBought,
            prestigeCount = PrestigeCount,
            totalPlayTimeSeconds = TotalPlayTimeSeconds
        };
    }
}