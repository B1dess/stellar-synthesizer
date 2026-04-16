using UnityEngine;
using UnityEngine.UI;
using IdleMerge.Config;
using IdleMerge.Core;

namespace IdleMerge.UI
{
    /// <summary>
    /// Top-level UI orchestrator. Wires Save/Load/Stats/Settings/About buttons
    /// in the top bar and holds references to major UI panels.
    /// </summary>
    public class UIManager : MonoBehaviour
    {
        public static UIManager Instance { get; private set; }

        [Header("Top Bar")] [SerializeField] private Button saveButton;
        [SerializeField] private Button loadButton;
        [SerializeField] private Button statsButton;
        [SerializeField] private Button settingsButton;
        [SerializeField] private Button aboutButton;

        [Header("Side Panel Tab Controller")] [SerializeField]
        private TabController sideTabController;

        [Header("Popups")] [SerializeField] private OfflineProgressPopup offlinePopup;

        [Header("About Tab")] [SerializeField] private AboutTabUI aboutTabUI;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;

            saveButton?.onClick.AddListener(() => GameManager.Instance?.Save());
            loadButton?.onClick.AddListener(() => GameManager.Instance?.Load());
            statsButton?.onClick.AddListener(() => sideTabController?.SwitchTo("Stats"));
            settingsButton?.onClick.AddListener(() => sideTabController?.SwitchTo("Settings"));
            aboutButton?.onClick.AddListener(() => sideTabController?.SwitchTo("About"));
        }

        public void ShowOfflineProgress(OfflinePayload payload)
        {
            if (offlinePopup == null)
            {
                Debug.LogWarning("[UIManager] offlinePopup is not assigned in the Inspector!");
                return;
            }

            offlinePopup.Show(payload);
        }

        public void SetupAbout(GameBalanceConfig config)
        {
            aboutTabUI?.Setup(config);
        }
    }
}