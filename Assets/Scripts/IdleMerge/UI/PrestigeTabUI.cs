using UnityEngine;
using UnityEngine.UI;
using TMPro;
using IdleMerge.Localization;
using IdleMerge.Systems;
using IdleMerge.Core;

namespace IdleMerge.UI
{
    public class PrestigeTabUI : MonoBehaviour
    {
        [Header("Displays")] [SerializeField] private TMP_Text descriptionText;
        [SerializeField] private TMP_Text currentBonusText;
        [SerializeField] private TMP_Text nextBonusText;
        [SerializeField] private TMP_Text requirementText;
        [SerializeField] private TMP_Text prestigeCountText;

        [Header("Button")] [SerializeField] private Button prestigeButton;

        private void Awake()
        {
            prestigeButton?.onClick.AddListener(OnPrestigeClicked);
        }

        private void OnEnable()
        {
            PrestigeSystem.OnPrestigePerformed += Refresh;
            PointsManager.OnPointsChanged += OnPointsChanged;
            LocalizationManager.OnLanguageChanged += RefreshButtonText;
            RefreshButtonText();
            Refresh();
        }

        private void OnDisable()
        {
            PrestigeSystem.OnPrestigePerformed -= Refresh;
            PointsManager.OnPointsChanged -= OnPointsChanged;
            LocalizationManager.OnLanguageChanged -= RefreshButtonText;
        }

        private void RefreshButtonText()
        {
            if (prestigeButton == null) return;
            var txt = prestigeButton.GetComponentInChildren<TMP_Text>();
            if (txt != null) txt.text = LocalizationManager.Instance.Get("btn_prestige");
        }

        private void Refresh()
        {
            if (PrestigeSystem.Instance == null) return;

            var loc = LocalizationManager.Instance;
            double currentMult = PrestigeSystem.Instance.GetPrestigeMultiplier();
            double nextMult = PrestigeSystem.Instance.GetNextPrestigeMultiplier();
            double threshold = PrestigeSystem.Instance.PrestigeThreshold;
            int count = PrestigeSystem.Instance.PrestigeCount;
            double sinceLast = StatsTracker.Instance != null
                ? StatsTracker.Instance.TotalPointsEarnedSinceLastPrestige
                : 0;

            if (descriptionText != null)
                descriptionText.text = loc.Get("prestige_description");

            if (currentBonusText != null)
                currentBonusText.text = loc.GetFormat("prestige_current_bonus", currentMult.ToString("F2"));

            if (nextBonusText != null)
                nextBonusText.text = loc.GetFormat("prestige_next_bonus", nextMult.ToString("F2"));

            if (requirementText != null)
                requirementText.text = loc.GetFormat("prestige_requirement",
                    NumberFormatter.Format(threshold),
                    NumberFormatter.Format(sinceLast),
                    NumberFormatter.Format(threshold));

            if (prestigeCountText != null)
                prestigeCountText.text = loc.GetFormat("prestige_count", count);

            UpdateButtonState();
        }

        private void OnPointsChanged(double _) => Refresh();

        private void UpdateButtonState()
        {
            if (prestigeButton != null)
                prestigeButton.interactable = PrestigeSystem.Instance?.CanPrestige() ?? false;
        }

        private void OnPrestigeClicked()
        {
            PrestigeSystem.Instance?.PerformPrestige();
        }
    }
}
