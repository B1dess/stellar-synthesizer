using UnityEngine;
using UnityEngine.UI;
using TMPro;
using IdleMerge.Config;
using IdleMerge.Core;
using IdleMerge.Localization;
using IdleMerge.Systems;

namespace IdleMerge.UI
{
    public class UpgradeShopItem : MonoBehaviour
    {
        [SerializeField] private Image iconImage;
        [SerializeField] private TMP_Text nameText;
        [SerializeField] private TMP_Text descriptionText;
        [SerializeField] private TMP_Text priceText;
        [SerializeField] private Button buyButton;
        [SerializeField] private GameObject purchasedOverlay;

        private UpgradeConfig _config;
        private bool _isPurchased;
        private TMP_Text _boughtText;
        private GameObject _boughtBG;

        private void Awake()
        {
            buyButton?.onClick.AddListener(OnBuyClicked);
            CreateBoughtText();
        }

        public void Setup(UpgradeConfig config, bool isPurchased)
        {
            _config = config;
            _isPurchased = isPurchased;

            if (iconImage != null && config.icon != null) iconImage.sprite = config.icon;
            var loc = LocalizationManager.Instance;
            if (nameText != null) nameText.text = loc.Get($"{config.id}_name");
            if (descriptionText != null) descriptionText.text = loc.Get($"{config.id}_desc");
            if (priceText != null) priceText.text = NumberFormatter.Format(config.cost);
            if (purchasedOverlay != null) purchasedOverlay.SetActive(isPurchased);

            ShowBought(isPurchased);
            UpdateAffordability();
        }

        public void UpdateAffordability()
        {
            if (buyButton == null) return;
            if (_isPurchased)
            {
                buyButton.interactable = false;
                return;
            }

            bool canAfford = PointsManager.Instance != null
                             && PointsManager.Instance.Points >= (_config?.cost ?? double.MaxValue);
            buyButton.interactable = canAfford;
        }

        private void OnBuyClicked()
        {
            if (_config == null) return;
            if (UpgradeSystem.Instance != null && UpgradeSystem.Instance.TryBuy(_config))
            {
                _isPurchased = true;
                if (purchasedOverlay != null) purchasedOverlay.SetActive(true);
                if (buyButton != null) buyButton.interactable = false;
                ShowBought(true);
            }
        }

        private void ShowBought(bool show)
        {
            if (_boughtBG == null) return;
            _boughtBG.SetActive(show);
            if (show && _boughtText != null)
                _boughtText.text = LocalizationManager.Instance.Get("upgrade_bought");
        }

        private void CreateBoughtText()
        {
            var bgGO = new GameObject("BoughtBG");
            bgGO.transform.SetParent(transform, false);

            var le = bgGO.AddComponent<LayoutElement>();
            le.ignoreLayout = true;

            var bgRect = bgGO.GetComponent<RectTransform>();
            bgRect.anchorMin = Vector2.zero;
            bgRect.anchorMax = Vector2.one;
            bgRect.offsetMin = Vector2.zero;
            bgRect.offsetMax = Vector2.zero;

            var bgImg = bgGO.AddComponent<Image>();
            bgImg.color = new Color(0f, 0f, 0f, 0.85f);

            // Text
            var textGO = new GameObject("BoughtText");
            textGO.transform.SetParent(bgGO.transform, false);

            var rect = textGO.AddComponent<RectTransform>();
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;

            textGO.AddComponent<CanvasRenderer>();
            _boughtText = textGO.AddComponent<TextMeshProUGUI>();
            _boughtText.fontSize = 20;
            _boughtText.fontStyle = FontStyles.Bold;
            _boughtText.alignment = TextAlignmentOptions.Center;
            _boughtText.color = new Color(0.2f, 0.9f, 0.3f, 1f); // green

            bgGO.transform.SetAsLastSibling();
            bgGO.SetActive(false);

            _boughtBG = bgGO;
        }
    }
}
