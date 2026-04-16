using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace IdleMerge.UI
{
    [Serializable]
    public class TabEntry
    {
        public string tabId;
        public Button tabButton;
        public GameObject tabContent;
    }

    public class TabController : MonoBehaviour
    {
        [SerializeField] private List<TabEntry> tabs = new();
        [SerializeField] private string defaultTabId;

        public string CurrentTabId { get; private set; }

        public static event Action<string> OnTabChanged;

        private void Start()
        {
            foreach (var tab in tabs)
            {
                string id = tab.tabId;
                tab.tabButton?.onClick.AddListener(() => SwitchTo(id));
            }

            SwitchTo(string.IsNullOrEmpty(defaultTabId) && tabs.Count > 0
                ? tabs[0].tabId
                : defaultTabId);
        }

        public void SwitchTo(string tabId)
        {
            CurrentTabId = tabId;

            foreach (var tab in tabs)
            {
                bool active = tab.tabId == tabId;
                if (tab.tabContent != null)
                {
                    // Force OnDisable/OnEnable cycle by deactivating first
                    if (active && tab.tabContent.activeSelf)
                        tab.tabContent.SetActive(false);
                    tab.tabContent.SetActive(active);
                }

                if (tab.tabButton != null)
                {
                    var img = tab.tabButton.GetComponent<Image>();
                }
            }

            OnTabChanged?.Invoke(tabId);
        }
    }
}