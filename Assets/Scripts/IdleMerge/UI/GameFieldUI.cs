using UnityEngine;
using TMPro;
using IdleMerge.Core;
using IdleMerge.Localization;

namespace IdleMerge.UI
{
    public class GameFieldUI : MonoBehaviour
    {
        [SerializeField] private TMP_Text pointsText;
        [SerializeField] private TMP_Text incomeText;

        private void OnEnable()
        {
            PointsManager.OnPointsChanged += UpdatePoints;
            PointsManager.OnIncomeChanged += UpdateIncome;
        }

        private void OnDisable()
        {
            PointsManager.OnPointsChanged -= UpdatePoints;
            PointsManager.OnIncomeChanged -= UpdateIncome;
        }

        private void Start()
        {
            if (PointsManager.Instance == null) return;
            UpdatePoints(PointsManager.Instance.Points);
            UpdateIncome(PointsManager.Instance.IncomePerSecond);
        }

        private void UpdatePoints(double pts)
        {
            if (pointsText != null) pointsText.text = NumberFormatter.Format(pts);
        }

        private void UpdateIncome(double income)
        {
            if (incomeText != null) incomeText.text = LocalizationManager.Instance.GetFormat("per_second", NumberFormatter.Format(income));
        }
    }
}