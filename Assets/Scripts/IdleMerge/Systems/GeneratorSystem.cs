using System;
using System.Collections.Generic;
using UnityEngine;
using IdleMerge.Config;
using IdleMerge.Core;
using IdleMerge.Field;
using IdleMerge.Persistence;

namespace IdleMerge.Systems
{
    public class ActiveGenerator
    {
        public GeneratorConfig Config { get; }
        public int MergeLevel { get; set; }
        public GameObject FieldObject { get; set; }

        public double IncomePerSecond => Config.GetIncomeAtLevel(MergeLevel);

        public ActiveGenerator(GeneratorConfig config, int mergeLevel)
        {
            Config = config;
            MergeLevel = mergeLevel;
        }
    }

    public class GeneratorSystem : MonoBehaviour
    {
        public static GeneratorSystem Instance { get; private set; }

        private List<GeneratorConfig> _configs = new();
        private List<ActiveGenerator> _activeGenerators = new();
        private HashSet<string> _permanentlyUnlocked = new();

        public IReadOnlyList<GeneratorConfig> Configs => _configs;
        public IReadOnlyList<ActiveGenerator> ActiveGenerators => _activeGenerators;

        public static event Action OnGeneratorsChanged;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
        }

        public void Initialize(List<GeneratorConfig> configs)
        {
            _configs = configs ?? new List<GeneratorConfig>();
        }
        

        public bool CanUnlock(GeneratorConfig config, double totalPointsEarned)
        {
            if (_permanentlyUnlocked.Contains(config.id))
                return true;

            bool unlocked = config.unlockConditionType switch
            {
                UnlockConditionType.None => true,
                UnlockConditionType.PointsReached => totalPointsEarned >= config.unlockValue,
                UnlockConditionType.GeneratorLevel =>
                    HasGeneratorAtLevel(config.unlockGeneratorId, (int) config.unlockValue),
                _ => false
            };

            if (unlocked)
                _permanentlyUnlocked.Add(config.id);

            return unlocked;
        }

        private bool HasGeneratorAtLevel(string configId, int level) =>
            _activeGenerators.Exists(g =>
                g.Config.id == configId && g.MergeLevel >= level);
        
        
        public bool TryBuy(GeneratorConfig config)
        {
            double cost = config.GetCostAtLevel(1);
            if (!PointsManager.Instance.TrySpend(cost)) return false;

            var gen = new ActiveGenerator(config, 1);
            _activeGenerators.Add(gen);
            
            if (FieldManager.Instance != null)
                FieldManager.Instance.SpawnGenerator(gen);

            RecalculateIncome();
            StatsTracker.Instance?.OnGeneratorBought();
            OnGeneratorsChanged?.Invoke();
            return true;
        }
        

        public ActiveGenerator MergeGenerators(ActiveGenerator a, ActiveGenerator b)
        {
            if (a == null || b == null) return null;
            if (a.Config.id != b.Config.id || a.MergeLevel != b.MergeLevel) return null;

            int newLevel = a.MergeLevel + 1;
            if (newLevel > a.Config.maxMergeLevel) return null;

            _activeGenerators.Remove(a);
            _activeGenerators.Remove(b);

            var merged = new ActiveGenerator(a.Config, newLevel);
            _activeGenerators.Add(merged);

            RecalculateIncome();
            StatsTracker.Instance?.OnMerge();
            OnGeneratorsChanged?.Invoke();
            return merged;
        }

        public void RemoveGenerator(ActiveGenerator gen)
        {
            if (_activeGenerators.Remove(gen))
            {
                RecalculateIncome();
                OnGeneratorsChanged?.Invoke();
            }
        }
        

        public void RecalculateIncome()
        {
            double total = 0;
            foreach (var g in _activeGenerators)
            {
                double genIncome = g.IncomePerSecond;
                genIncome *= UpgradeSystem.Instance?.GetGeneratorIncomeMultiplier(g.Config.id) ?? 1.0;
                total += genIncome;
            }

            total *= UpgradeSystem.Instance?.GetGlobalIncomeMultiplier() ?? 1.0;
            total *= PrestigeSystem.Instance?.GetPrestigeMultiplier() ?? 1.0;

            PointsManager.Instance.SetIncomePerSecond(total);
        }
        

        public void LoadUnlocked(List<string> ids)
        {
            _permanentlyUnlocked = new HashSet<string>(ids ?? new List<string>());
        }

        public List<string> SaveUnlocked() => new List<string>(_permanentlyUnlocked);

        public void LoadFrom(List<SavedGenerator> saved)
        {
            _activeGenerators.Clear();
            foreach (var s in saved)
            {
                var cfg = _configs.Find(c => c.id == s.configId);
                if (cfg == null)
                {
                    Debug.LogWarning($"[GeneratorSystem] Unknown configId: {s.configId}");
                    continue;
                }

                _activeGenerators.Add(new ActiveGenerator(cfg, Mathf.Max(1, s.mergeLevel)));
            }

            RecalculateIncome();
        }

        public List<SavedGenerator> ToSaveData(IReadOnlyList<Field.GeneratorObject> fieldObjects)
        {
            var result = new List<SavedGenerator>();
            foreach (var obj in fieldObjects)
            {
                if (obj == null || obj.Generator == null) continue;
                var pos = obj.GetAnchoredPosition();
                result.Add(new SavedGenerator
                {
                    configId = obj.Generator.Config.id,
                    mergeLevel = obj.Generator.MergeLevel,
                    posX = pos.x,
                    posY = pos.y
                });
            }

            return result;
        }

        public void ClearAll()
        {
            _activeGenerators.Clear();
            RecalculateIncome();
            OnGeneratorsChanged?.Invoke();
        }

        public void ResetUnlocked()
        {
            _permanentlyUnlocked.Clear();
        }
    }
}