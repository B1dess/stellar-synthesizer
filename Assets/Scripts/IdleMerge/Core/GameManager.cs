using System.Collections;
using UnityEngine;
using IdleMerge.Config;
using IdleMerge.Field;
using IdleMerge.Localization;
using IdleMerge.Persistence;
using IdleMerge.Systems;
using IdleMerge.UI;

namespace IdleMerge.Core
{
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        [Header("Config")] [SerializeField] private GameBalanceConfig balanceConfig;
        
        [Header("Systems (auto-found if left empty)")] [SerializeField]
        private PointsManager pointsManager;

        [SerializeField] private OfflineProgressManager offlineManager;
        [SerializeField] private GeneratorSystem generatorSystem;
        [SerializeField] private UpgradeSystem upgradeSystem;
        [SerializeField] private PrestigeSystem prestigeSystem;
        [SerializeField] private StatsTracker statsTracker;
        [SerializeField] private LocalizationManager localizationManager;
        [SerializeField] private FieldManager fieldManager;
        [SerializeField] private UIManager uiManager;

        public double StartingPoints => balanceConfig != null ? balanceConfig.startingPoints : 0;

        private float _autoSaveTimer;
        private SaveData _lastLoadedSave;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            if (transform.parent != null)
                transform.SetParent(null);
            DontDestroyOnLoad(gameObject);

            ResolveReferences();
        }

        private void Start()
        {
            InitializeSystems();
            LoadGame();
        }

        private void Update()
        {
            _autoSaveTimer += Time.deltaTime;
            if (balanceConfig != null && _autoSaveTimer >= balanceConfig.autoSaveInterval)
            {
                _autoSaveTimer = 0f;
                Save();
            }
        }

        private void OnApplicationQuit()
        {
            Save();
        }

        private void OnApplicationPause(bool pauseStatus)
        {
            if (pauseStatus) Save();
        }
        

        private void ResolveReferences()
        {
            pointsManager ??= FindObjectOfType<PointsManager>();
            offlineManager ??= FindObjectOfType<OfflineProgressManager>();
            generatorSystem ??= FindObjectOfType<GeneratorSystem>();
            upgradeSystem ??= FindObjectOfType<UpgradeSystem>();
            prestigeSystem ??= FindObjectOfType<PrestigeSystem>();
            statsTracker ??= FindObjectOfType<StatsTracker>();
            localizationManager ??= FindObjectOfType<LocalizationManager>();
            fieldManager ??= FindObjectOfType<FieldManager>();
            uiManager ??= FindObjectOfType<UIManager>();
            
            if (GetComponent<UI.DebugConsole>() == null)
                gameObject.AddComponent<UI.DebugConsole>();
        }

        private void InitializeSystems()
        {
            if (balanceConfig == null)
            {
                Debug.LogError("[GameManager] GameBalanceConfig is not assigned!");
                return;
            }

            generatorSystem?.Initialize(balanceConfig.generators);
            upgradeSystem?.Initialize(balanceConfig.upgrades);
            prestigeSystem?.Initialize(balanceConfig.prestigeConfig);
            offlineManager?.Initialize(balanceConfig);
            localizationManager?.Initialize(balanceConfig.languages, "en");
            uiManager?.SetupAbout(balanceConfig);
        }
        

        public void Save()
        {
            if (generatorSystem == null) return;

            var data = new SaveData
            {
                points = pointsManager?.Points ?? 0,
                generators = fieldManager?.GetSaveData() ?? new System.Collections.Generic.List<SavedGenerator>(),
                purchasedUpgradeIds = upgradeSystem?.ToSaveData() ?? new System.Collections.Generic.List<string>(),
                unlockedGeneratorIds = generatorSystem?.SaveUnlocked() ?? new System.Collections.Generic.List<string>(),
                prestige = prestigeSystem?.ToSaveData() ?? new PrestigeSaveData(),
                stats = statsTracker?.ToSaveData() ?? new StatsSaveData(),
                settings = BuildSettingsSave()
            };

            SaveSystem.Save(data);
        }

        public void Load()
        {
            var data = SaveSystem.Load();
            ApplySaveData(data);
        }

        private void LoadGame()
        {
            var data = SaveSystem.Load();
            _lastLoadedSave = data;
            
            ApplySaveData(data);
            
            double currentIncome = pointsManager?.IncomePerSecond ?? 0;
            var offlinePayload = offlineManager?.CalculateOfflineProgress(data.lastSaveTime, currentIncome);
            
            if (offlinePayload != null && offlinePayload.PointsEarned > 0)
            {
                pointsManager?.AddPoints(offlinePayload.PointsEarned);
                StartCoroutine(ShowOfflinePopupDelayed(offlinePayload));
            }
        }

        private IEnumerator ShowOfflinePopupDelayed(OfflinePayload payload)
        {
            yield return null;
            uiManager?.ShowOfflineProgress(payload);
        }

        private void ApplySaveData(SaveData data)
        {
            if (data == null) data = new SaveData();
            
            ApplySettings(data.settings);

            statsTracker?.LoadFrom(data.stats);
            statsTracker?.ApplyLegacyPrestigeProgressIfNeeded(
                balanceConfig?.prestigeConfig != null ? balanceConfig.prestigeConfig.pointsRequiredForPrestige : 0);
            prestigeSystem?.LoadFrom(data.prestige);
            
            upgradeSystem?.LoadFrom(data.purchasedUpgradeIds);
            
            generatorSystem?.LoadUnlocked(data.unlockedGeneratorIds);
            
            generatorSystem?.LoadFrom(data.generators);
            fieldManager?.LoadSavedGenerators(data.generators);
            
            double startPoints = (balanceConfig != null) ? balanceConfig.startingPoints : 0;
            pointsManager?.SetPoints(data.points > 0 ? data.points : startPoints);
            
            generatorSystem?.RecalculateIncome();
        }

        private void ApplySettings(SettingsSaveData settings)
        {
            if (settings == null) return;
            NumberFormatter.SetFormat(settings.numberFormat);
            localizationManager?.SetLanguage(settings.language);
        }

        private SettingsSaveData BuildSettingsSave() => new SettingsSaveData
        {
            language = localizationManager?.CurrentLanguageCode ?? "en",
            numberFormat = NumberFormatter.GetCurrentFormat()
        };

        public void SaveSettings()
        {
            Save();
        }
        

        public void ClearAllGenerators()
        {
            fieldManager?.ClearAll();
            generatorSystem?.ClearAll();
        }
        
        public void ResetAllProgress()
        {
            fieldManager?.ClearAll();
            generatorSystem?.ClearAll();
            generatorSystem?.ResetUnlocked();
            upgradeSystem?.ClearAll();
            prestigeSystem?.ResetAll();
            statsTracker?.ResetAll();

            double startPoints = (balanceConfig != null) ? balanceConfig.startingPoints : 0;
            pointsManager?.SetPoints(startPoints);
            pointsManager?.SetIncomePerSecond(0);

            Save();
            Debug.Log("[GameManager] All progress has been reset.");
        }
    }
}