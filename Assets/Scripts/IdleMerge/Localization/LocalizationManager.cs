using System;
using System.Collections.Generic;
using UnityEngine;

namespace IdleMerge.Localization
{
    public class LocalizationManager : MonoBehaviour
    {
        public static LocalizationManager Instance { get; private set; }

        [SerializeField] private string defaultLanguageCode = "en";

        private List<LocalizationAsset> _languages = new();
        private LocalizationAsset _current;

        public static event Action OnLanguageChanged;

        public IReadOnlyList<LocalizationAsset> AvailableLanguages => _languages;
        public string CurrentLanguageCode => _current != null ? _current.languageCode : defaultLanguageCode;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
        }

        public void Initialize(List<LocalizationAsset> languages, string savedLanguageCode)
        {
            _languages = languages ?? new List<LocalizationAsset>();
            SetLanguage(savedLanguageCode);
        }

        public void SetLanguage(string code)
        {
            var lang = _languages.Find(l =>
                string.Equals(l.languageCode, code, StringComparison.OrdinalIgnoreCase));

            if (lang == null && _languages.Count > 0)
                lang = _languages.Find(l => l.languageCode == defaultLanguageCode) ?? _languages[0];

            if (lang == null) return;

            _current = lang;
            OnLanguageChanged?.Invoke();
        }

        public string Get(string key)
        {
            if (_current == null) return $"[{key}]";
            return _current.Get(key);
        }

        public string GetFormat(string key, params object[] args)
        {
            var template = Get(key);
            try
            {
                return string.Format(template, args);
            }
            catch
            {
                return template;
            }
        }
    }
}