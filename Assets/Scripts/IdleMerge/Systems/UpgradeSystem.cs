using System;
using System.Collections.Generic;
using UnityEngine;
using IdleMerge.Config;
using IdleMerge.Core;

namespace IdleMerge.Systems
{
    public class UpgradeSystem : MonoBehaviour
    {
        public static UpgradeSystem Instance { get; private set; }

        private List<UpgradeConfig> _configs = new();
        private HashSet<string> _purchased = new();

        public IReadOnlyList<UpgradeConfig> Configs => _configs;
        public IReadOnlyCollection<string> Purchased => _purchased;

        public static event Action OnUpgradesChanged;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
        }

        public void Initialize(List<UpgradeConfig> configs)
        {
            _configs = configs ?? new List<UpgradeConfig>();
        }

        public bool IsPurchased(string id) => _purchased.Contains(id);

        public bool TryBuy(UpgradeConfig config)
        {
            if (config == null || IsPurchased(config.id)) return false;
            if (!PointsManager.Instance.TrySpend(config.cost)) return false;

            _purchased.Add(config.id);
            GeneratorSystem.Instance?.RecalculateIncome();
            StatsTracker.Instance?.OnUpgradeBought();
            OnUpgradesChanged?.Invoke();
            return true;
        }
        

        public double GetGlobalIncomeMultiplier()
        {
            double mult = 1.0;
            foreach (var id in _purchased)
            {
                var cfg = _configs.Find(c => c.id == id);
                if (cfg != null && cfg.effectType == UpgradeEffectType.GlobalIncomeMultiplier)
                    mult *= cfg.effectValue;
            }

            return mult;
        }

        public double GetGeneratorIncomeMultiplier(string generatorId)
        {
            double mult = 1.0;
            foreach (var id in _purchased)
            {
                var cfg = _configs.Find(c => c.id == id);
                if (cfg != null
                    && cfg.effectType == UpgradeEffectType.GeneratorIncomeMultiplier
                    && cfg.targetGeneratorId == generatorId)
                    mult *= cfg.effectValue;
            }

            return mult;
        }

        public double GetOfflineMultiplier()
        {
            double mult = 1.0;
            foreach (var id in _purchased)
            {
                var cfg = _configs.Find(c => c.id == id);
                if (cfg != null && cfg.effectType == UpgradeEffectType.OfflineProgressMultiplier)
                    mult *= cfg.effectValue;
            }

            return mult;
        }
        

        public void LoadFrom(List<string> ids)
        {
            _purchased = new HashSet<string>(ids ?? new List<string>());
        }

        public void ClearAll()
        {
            _purchased.Clear();
            OnUpgradesChanged?.Invoke();
        }

        public List<string> ToSaveData() => new List<string>(_purchased);
    }
}