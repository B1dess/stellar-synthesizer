using UnityEngine;

namespace IdleMerge.Config
{
    public enum UpgradeEffectType
    {
        GlobalIncomeMultiplier,
        GeneratorIncomeMultiplier,
        OfflineProgressMultiplier
    }

    [CreateAssetMenu(fileName = "UpgradeConfig", menuName = "IdleMerge/UpgradeConfig")]
    public class UpgradeConfig : ScriptableObject
    {
        [Header("Identity")] public string id;
        public string displayName;
        [TextArea(1, 3)] public string description;
        public Sprite icon;

        [Header("Economy")] public double cost;

        [Header("Effect")] public UpgradeEffectType effectType;

        [Tooltip("GeneratorIncomeMultiplier only: which generator ID to target.")]
        public string targetGeneratorId;

        [Tooltip("Multiplier value: e.g. 2.0 = double income, 1.5 = +50%.")]
        public double effectValue = 2.0;
    }
}