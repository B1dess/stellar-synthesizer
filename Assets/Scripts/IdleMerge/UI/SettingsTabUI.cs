using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using IdleMerge.Localization;

namespace IdleMerge.UI
{
    public class SettingsTabUI : MonoBehaviour
    {
        [Header("Language")] [SerializeField] private TMP_Dropdown languageDropdown;

        [Header("Number Format")] [SerializeField]
        private TMP_Dropdown numberFormatDropdown;

        [Header("Quit")] [SerializeField] private Button saveAndQuitButton;

        [Header("Reset")] [SerializeField] private Button resetProgressButton;

        private const int ResetClicksRequired = 5;
        private int _resetClicksRemaining;
        private TMP_Text _resetButtonText;

        private static readonly string[] FormatIds = { NumberFormatter.FormatNormal, NumberFormatter.FormatScientific };
        private static readonly string[] FormatKeys = { "format_normal", "format_scientific" };

        private void Awake()
        {
            languageDropdown?.onValueChanged.AddListener(OnLanguageChanged);
            numberFormatDropdown?.onValueChanged.AddListener(OnFormatChanged);
            saveAndQuitButton?.onClick.AddListener(OnSaveAndQuit);
            resetProgressButton?.onClick.AddListener(OnResetClicked);

            if (resetProgressButton != null)
                _resetButtonText = resetProgressButton.GetComponentInChildren<TMP_Text>();
        }

        private void OnEnable()
        {
            LocalizationManager.OnLanguageChanged += RefreshLanguageDropdown;
            LocalizationManager.OnLanguageChanged += RefreshFormatDropdown;
            LocalizationManager.OnLanguageChanged += RefreshResetButton;
            LocalizationManager.OnLanguageChanged += RefreshQuitButton;
            RefreshLanguageDropdown();
            RefreshFormatDropdown();
            RefreshQuitButton();
            ResetCountdown();
        }

        private void OnDisable()
        {
            LocalizationManager.OnLanguageChanged -= RefreshLanguageDropdown;
            LocalizationManager.OnLanguageChanged -= RefreshFormatDropdown;
            LocalizationManager.OnLanguageChanged -= RefreshResetButton;
            LocalizationManager.OnLanguageChanged -= RefreshQuitButton;
        }

        // ── Language ──────────────────────────────────────────────────────────

        private void RefreshLanguageDropdown()
        {
            if (languageDropdown == null || LocalizationManager.Instance == null) return;

            var langs = LocalizationManager.Instance.AvailableLanguages;
            var options = new List<TMP_Dropdown.OptionData>();
            int selectedIndex = 0;

            for (int i = 0; i < langs.Count; i++)
            {
                options.Add(new TMP_Dropdown.OptionData(langs[i].languageDisplayName));
                if (langs[i].languageCode == LocalizationManager.Instance.CurrentLanguageCode)
                    selectedIndex = i;
            }

            languageDropdown.ClearOptions();
            languageDropdown.AddOptions(options);
            languageDropdown.SetValueWithoutNotify(selectedIndex);
        }

        private void OnLanguageChanged(int index)
        {
            if (LocalizationManager.Instance == null) return;
            var langs = LocalizationManager.Instance.AvailableLanguages;
            if (index >= 0 && index < langs.Count)
                LocalizationManager.Instance.SetLanguage(langs[index].languageCode);

            Core.GameManager.Instance?.SaveSettings();
        }

        // ── Number Format ─────────────────────────────────────────────────────

        private void RefreshFormatDropdown()
        {
            if (numberFormatDropdown == null) return;

            var options = new List<TMP_Dropdown.OptionData>();
            int selectedIndex = 0;
            string current = NumberFormatter.GetCurrentFormat();

            var loc = LocalizationManager.Instance;
            for (int i = 0; i < FormatIds.Length; i++)
            {
                string label = loc != null ? loc.Get(FormatKeys[i]) : FormatKeys[i];
                options.Add(new TMP_Dropdown.OptionData(label));
                if (FormatIds[i] == current)
                    selectedIndex = i;
            }

            numberFormatDropdown.ClearOptions();
            numberFormatDropdown.AddOptions(options);
            numberFormatDropdown.SetValueWithoutNotify(selectedIndex);
        }

        private void OnFormatChanged(int index)
        {
            if (index >= 0 && index < FormatIds.Length)
            {
                NumberFormatter.SetFormat(FormatIds[index]);
                Core.GameManager.Instance?.SaveSettings();

                // Force all UI to refresh with new format
                var pm = Core.PointsManager.Instance;
                if (pm != null)
                {
                    pm.SetPoints(pm.Points);
                    pm.SetIncomePerSecond(pm.IncomePerSecond);
                }
            }
        }

        // ── Save & Quit ───────────────────────────────────────────────────────

        private void RefreshQuitButton()
        {
            if (saveAndQuitButton == null) return;
            var txt = saveAndQuitButton.GetComponentInChildren<TMP_Text>();
            if (txt != null) txt.text = LocalizationManager.Instance.Get("btn_save_and_quit");
        }

        private void OnSaveAndQuit()
        {
            Core.GameManager.Instance?.Save();
            Application.Quit();
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#endif
        }

        // ── Reset Progress ────────────────────────────────────────────────────

        private void ResetCountdown()
        {
            _resetClicksRemaining = ResetClicksRequired;
            RefreshResetButton();
        }

        private void OnResetClicked()
        {
            _resetClicksRemaining--;

            if (_resetClicksRemaining <= 0)
            {
                Core.GameManager.Instance?.ResetAllProgress();
                ResetCountdown();
            }
            else
            {
                RefreshResetButton();
            }
        }

        private void RefreshResetButton()
        {
            if (_resetButtonText == null) return;
            var loc = LocalizationManager.Instance;
            _resetButtonText.text = loc.GetFormat("btn_reset_progress", _resetClicksRemaining);
        }
    }
}
