using System;
using System.Collections.Generic;
using UnityEngine;

namespace IdleMerge.Localization
{
    [Serializable]
    public class LocalizationEntry
    {
        public string key;
        [TextArea(1, 3)] public string value;
    }

    [CreateAssetMenu(fileName = "Localization_EN", menuName = "IdleMerge/LocalizationAsset")]
    public class LocalizationAsset : ScriptableObject
    {
        public string languageCode; // "en", "uk"
        public string languageDisplayName; // "English", "Українська"
        public List<LocalizationEntry> entries = new();

        private Dictionary<string, string> _lookup;

        public string Get(string key)
        {
            if (_lookup == null) BuildLookup();
            return _lookup.TryGetValue(key, out var val) ? val : $"[{key}]";
        }

        private void BuildLookup()
        {
            _lookup = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            foreach (var e in entries)
                if (!string.IsNullOrEmpty(e.key))
                    _lookup[e.key] = e.value;
        }

        private void OnValidate() => _lookup = null;
    }
}