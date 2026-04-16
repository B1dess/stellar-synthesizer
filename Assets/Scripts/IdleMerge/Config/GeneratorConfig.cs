using UnityEngine;

namespace IdleMerge.Config
{
    public enum UnlockConditionType
    {
        None,
        PointsReached,
        GeneratorLevel
    }

    [CreateAssetMenu(fileName = "GeneratorConfig", menuName = "IdleMerge/GeneratorConfig")]
    public class GeneratorConfig : ScriptableObject
    {
        [Header("Identity")] public string id;
        public string displayName;
        public Sprite icon;

        [Header("Economy")] public double baseCost;
        public double baseIncomePerSecond;
        public int maxMergeLevel = 5;

        [Header("Unlock Condition")] public UnlockConditionType unlockConditionType = UnlockConditionType.None;

        [Tooltip("PointsReached: total points earned needed. GeneratorLevel: level needed.")]
        public double unlockValue;

        [Tooltip("GeneratorLevel only: which generator ID to check.")]
        public string unlockGeneratorId;

        [Tooltip("Shown in UI when locked. Use {0} for the required value.")]
        public string unlockDescription;

        /// <summary>Returns income per second at the given merge level (1-based).
        /// Uses 2.5^(level-1) so merging always yields +25% income.</summary>
        public double GetIncomeAtLevel(int level)
        {
            return baseIncomePerSecond * System.Math.Pow(2.5, level - 1);
        }

        /// <summary>Returns purchase cost at the given merge level (1-based).</summary>
        public double GetCostAtLevel(int level)
        {
            return baseCost * System.Math.Pow(2.0, level - 1);
        }
    }
}