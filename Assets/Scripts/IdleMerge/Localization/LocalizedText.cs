using UnityEngine;
using TMPro;

namespace IdleMerge.Localization
{
    [RequireComponent(typeof(TMP_Text))]
    public class LocalizedText : MonoBehaviour
    {
        [SerializeField] private string localizationKey;

        private TMP_Text _text;

        private void Awake() => _text = GetComponent<TMP_Text>();

        private void OnEnable()
        {
            LocalizationManager.OnLanguageChanged += Refresh;
            Refresh();
        }

        private void OnDisable()
        {
            LocalizationManager.OnLanguageChanged -= Refresh;
        }

        public void SetKey(string key)
        {
            localizationKey = key;
            Refresh();
        }

        private void Refresh()
        {
            if (_text == null || string.IsNullOrEmpty(localizationKey)) return;
            if (LocalizationManager.Instance != null)
                _text.text = LocalizationManager.Instance.Get(localizationKey);
        }
    }
}