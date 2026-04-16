using UnityEngine;

namespace IdleMerge.Config
{
    [CreateAssetMenu(fileName = "PrestigeConfig", menuName = "IdleMerge/PrestigeConfig")]
    public class PrestigeConfig : ScriptableObject
    {
        [Tooltip("Stardust that must be earned since the last prestige (resets each prestige). Not lifetime total.")]
        public double pointsRequiredForPrestige = 1_000_000;

        [Tooltip("Added multiplier bonus per prestige. 0.1 = +10% income per prestige.")]
        public double multiplierPerPrestige = 0.1;

        [Tooltip("Maximum prestige multiplier cap. 0 means no cap.")]
        public double maxMultiplier = 0;

        [Tooltip("Fraction of current points kept after prestige. 0 = full reset.")]
        public double pointsRetainFraction = 0.0;

        /// <summary>Returns the total income multiplier for a given prestige count.</summary>
        public double GetPrestigeMultiplier(int prestigeCount)
        {
            double mult = 1.0 + prestigeCount * multiplierPerPrestige;
            if (maxMultiplier > 0)
                mult = System.Math.Min(mult, maxMultiplier);
            return mult;
        }
    }
}