using System.Collections.Generic;
using UnityEngine;
using IdleMerge.Core;
using IdleMerge.Systems;

namespace IdleMerge.UI
{
    public class UpgradesTabUI : MonoBehaviour
    {
        [SerializeField] private Transform listContainer;
        [SerializeField] private GameObject upgradeShopItemPrefab;

        private readonly List<UpgradeShopItem> _items = new();

        private void OnEnable()
        {
            UpgradeSystem.OnUpgradesChanged += Refresh;
            PointsManager.OnPointsChanged += OnPointsChanged;
            Refresh();
        }

        private void OnDisable()
        {
            UpgradeSystem.OnUpgradesChanged -= Refresh;
            PointsManager.OnPointsChanged -= OnPointsChanged;
        }

        private void Refresh()
        {
            if (UpgradeSystem.Instance == null || upgradeShopItemPrefab == null) return;

            var configs = UpgradeSystem.Instance.Configs;
            EnsureItemCount(configs.Count);

            for (int i = 0; i < configs.Count; i++)
            {
                bool purchased = UpgradeSystem.Instance.IsPurchased(configs[i].id);
                _items[i].Setup(configs[i], purchased);
            }
        }

        private void OnPointsChanged(double _)
        {
            foreach (var item in _items)
                item.UpdateAffordability();
        }

        private void EnsureItemCount(int count)
        {
            while (_items.Count < count)
            {
                var go = Instantiate(upgradeShopItemPrefab, listContainer);
                _items.Add(go.GetComponent<UpgradeShopItem>());
            }

            while (_items.Count > count)
            {
                int last = _items.Count - 1;
                Destroy(_items[last].gameObject);
                _items.RemoveAt(last);
            }
        }
    }
}
