using UnityEngine;
using TMPro;
using IdleMerge.Core;
using IdleMerge.Localization;
using IdleMerge.Systems;

namespace IdleMerge.UI
{
    public class StatsTabUI : MonoBehaviour
    {
        [SerializeField] private TMP_Text currentPointsText;
        [SerializeField] private TMP_Text totalPointsText;
        [SerializeField] private TMP_Text incomeText;
        [SerializeField] private TMP_Text generatorsBoughtText;
        [SerializeField] private TMP_Text mergeCountText;
        [SerializeField] private TMP_Text upgradesBoughtText;
        [SerializeField] private TMP_Text prestigeCountText;
        [SerializeField] private TMP_Text playTimeText;

        private void OnEnable()
        {
            Refresh();
        }
        
        private void Update()
        {
            Refresh();
        }

        private void Refresh()
        {
            var stats = StatsTracker.Instance;
            var points = PointsManager.Instance;
            var loc = LocalizationManager.Instance;

            if (currentPointsText != null && points != null)
                currentPointsText.text = loc.GetFormat("stat_points", NumberFormatter.Format(points.Points));

            if (totalPointsText != null && stats != null)
                totalPointsText.text = loc.GetFormat("stat_total_earned", NumberFormatter.Format(stats.TotalPointsEarned));

            if (incomeText != null && points != null)
                incomeText.text = loc.GetFormat("stat_income", NumberFormatter.Format(points.IncomePerSecond));

            if (generatorsBoughtText != null && stats != null)
                generatorsBoughtText.text = loc.GetFormat("stat_generators_bought", stats.GeneratorsBought);

            if (mergeCountText != null && stats != null)
                mergeCountText.text = loc.GetFormat("stat_merges", stats.MergeCount);

            if (upgradesBoughtText != null && stats != null)
                upgradesBoughtText.text = loc.GetFormat("stat_upgrades_bought", stats.UpgradesBought);

            if (prestigeCountText != null && stats != null)
                prestigeCountText.text = loc.GetFormat("stat_prestiges", stats.PrestigeCount);

            if (playTimeText != null && stats != null)
                playTimeText.text = loc.GetFormat("stat_play_time", FormatTime(stats.TotalPlayTimeSeconds));
        }

        private string FormatTime(double seconds)
        {
            int h = (int) (seconds / 3600);
            int m = (int) (seconds % 3600 / 60);
            int s = (int) (seconds % 60);
            var loc = LocalizationManager.Instance;
            return h > 0
                ? loc.GetFormat("time_hms", h, m, s)
                : loc.GetFormat("time_ms", m, s);
        }
    }
}
