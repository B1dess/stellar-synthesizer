using UnityEngine;
using UnityEngine.UI;
using TMPro;
using IdleMerge.Config;
using IdleMerge.Core;
using IdleMerge.Localization;
using IdleMerge.Systems;

namespace IdleMerge.UI
{
    public class GeneratorShopItem : MonoBehaviour
    {
        [SerializeField] private Image iconImage;
        [SerializeField] private TMP_Text nameText;
        [SerializeField] private TMP_Text incomeText;
        [SerializeField] private TMP_Text priceText;
        [SerializeField] private TMP_Text unlockText;
        [SerializeField] private Button buyButton;
        [SerializeField] private GameObject lockedOverlay;

        private GeneratorConfig _config;
        private bool _isUnlocked;
        private GameObject _unlockBG;

        private void Awake()
        {
            buyButton?.onClick.AddListener(OnBuyClicked);
            EnsureUnlockText();
        }

        public void Setup(GeneratorConfig config, bool isUnlocked)
        {
            _config = config;
            _isUnlocked = isUnlocked;

            if (iconImage != null && config.icon != null)
                iconImage.sprite = config.icon;

            var loc = LocalizationManager.Instance;
            if (nameText != null) nameText.text = loc.Get($"gen_{config.id}_name");
            if (incomeText != null) incomeText.text = loc.GetFormat("per_second", NumberFormatter.Format(config.GetIncomeAtLevel(1)));
            if (priceText != null) priceText.text = NumberFormatter.Format(config.GetCostAtLevel(1));

            if (lockedOverlay != null) lockedOverlay.SetActive(!isUnlocked);

            var unlockRoot = _unlockBG != null ? _unlockBG : unlockText?.gameObject;
            if (unlockText != null)
            {
                unlockRoot?.SetActive(!isUnlocked);
                if (!isUnlocked)
                {
                    var unlockKey = $"gen_{config.id}_unlock";
                    var localized = loc.Get(unlockKey);
                    unlockText.text = localized.StartsWith("[")
                        ? (string.IsNullOrEmpty(config.unlockDescription) ? loc.Get("locked") : config.unlockDescription)
                        : localized;
                }
            }

            UpdateAffordability();
        }

        public void UpdateAffordability()
        {
            if (buyButton == null) return;
            bool canAfford = _isUnlocked
                             && PointsManager.Instance != null
                             && PointsManager.Instance.Points >= (_config?.GetCostAtLevel(1) ?? double.MaxValue);
            buyButton.interactable = canAfford;
        }

        private void OnBuyClicked()
        {
            if (_config == null) return;
            GeneratorSystem.Instance?.TryBuy(_config);
        }

        /// <summary>Creates unlockText at runtime if not assigned in the Inspector.</summary>
        private void EnsureUnlockText()
        {
            if (unlockText != null) return;

            // Background panel
            var bgGO = new GameObject("UnlockBG");
            bgGO.transform.SetParent(transform, false);

            var bgLayout = bgGO.AddComponent<LayoutElement>();
            bgLayout.ignoreLayout = true;

            var bgRect = bgGO.GetComponent<RectTransform>();
            bgRect.anchorMin = new Vector2(0, 0);
            bgRect.anchorMax = new Vector2(1, 1);
            bgRect.offsetMin = Vector2.zero;
            bgRect.offsetMax = Vector2.zero;

            var bgImg = bgGO.AddComponent<Image>();
            bgImg.color = new Color(0f, 0f, 0f, 0.85f);
            _unlockBG = bgGO;

            // Text on top of background
            var go = new GameObject("UnlockText");
            go.transform.SetParent(bgGO.transform, false);

            var rect = go.AddComponent<RectTransform>();
            rect.anchorMin = new Vector2(0, 0);
            rect.anchorMax = new Vector2(1, 1);
            rect.offsetMin = new Vector2(10, 5);
            rect.offsetMax = new Vector2(-10, -5);

            go.AddComponent<CanvasRenderer>();
            unlockText = go.AddComponent<TextMeshProUGUI>();
            unlockText.fontSize = 14;
            unlockText.enableAutoSizing = true;
            unlockText.fontSizeMin = 10;
            unlockText.fontSizeMax = 16;
            unlockText.alignment = TextAlignmentOptions.Center;
            unlockText.color = new Color(1f, 0.3f, 0.3f, 1f); // red
            unlockText.enableWordWrapping = true;

            // Place above LockedOverlay (render on top)
            bgGO.transform.SetAsLastSibling();
            bgGO.SetActive(false);
        }
    }
}
