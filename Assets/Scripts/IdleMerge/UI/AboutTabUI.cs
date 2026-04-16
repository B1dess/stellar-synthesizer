using UnityEngine;
using UnityEngine.UI;
using TMPro;
using IdleMerge.Config;
using IdleMerge.Localization;

namespace IdleMerge.UI
{
    public class AboutTabUI : MonoBehaviour
    {
        [SerializeField] private TMP_Text descriptionText;
        [SerializeField] private TMP_Text authorText;

        private GameBalanceConfig _config;

        public void Setup(GameBalanceConfig config)
        {
            _config = config;
            Refresh();
        }

        private void OnEnable()
        {
            LocalizationManager.OnLanguageChanged += Refresh;
            Refresh();
        }

        private void OnDisable()
        {
            LocalizationManager.OnLanguageChanged -= Refresh;
        }

        private void Refresh()
        {
            if (_config == null) return;
            var loc = LocalizationManager.Instance;
            if (loc == null) return;

            if (descriptionText != null) descriptionText.text = loc.Get("about_description");
            if (authorText != null) authorText.text = loc.GetFormat("about_author", _config.authorName);
        }
    }
}
