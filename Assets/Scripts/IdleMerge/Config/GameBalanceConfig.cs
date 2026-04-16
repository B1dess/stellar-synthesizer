using System.Collections.Generic;
using UnityEngine;
using IdleMerge.Localization;
using LocalizationAsset = IdleMerge.Localization.LocalizationAsset;

namespace IdleMerge.Config
{
    [CreateAssetMenu(fileName = "GameBalanceConfig", menuName = "IdleMerge/GameBalanceConfig")]
    public class GameBalanceConfig : ScriptableObject
    {
        [Header("Generators")] public List<GeneratorConfig> generators = new();

        [Header("Upgrades")] public List<UpgradeConfig> upgrades = new();

        [Header("Prestige")] public PrestigeConfig prestigeConfig;

        [Header("Localization")] public List<LocalizationAsset> languages = new();

        [Header("Offline Progress")] [Tooltip("Maximum hours of offline income to award.")]
        public float offlineMaxHours = 8f;

        [Header("General Balance")] [Tooltip("Points given to new players on first run.")]
        public double startingPoints = 1000000;

        [Tooltip("Auto-save interval in seconds.")]
        public float autoSaveInterval = 60f;

        [Header("About")] [TextArea(2, 5)] public string gameDescription;
        public string authorName;
    }
}