using System.Collections.Generic;
using UnityEngine;
using IdleMerge.Core;
using IdleMerge.Systems;

namespace IdleMerge.UI
{
    public class GeneratorsTabUI : MonoBehaviour
    {
        [SerializeField] private Transform listContainer;
        [SerializeField] private GameObject generatorShopItemPrefab;

        private readonly List<GeneratorShopItem> _items = new();

        private void OnEnable()
        {
            GeneratorSystem.OnGeneratorsChanged += Refresh;
            PointsManager.OnPointsChanged += OnPointsChanged;
            Refresh();
        }

        private void OnDisable()
        {
            GeneratorSystem.OnGeneratorsChanged -= Refresh;
            PointsManager.OnPointsChanged -= OnPointsChanged;
        }

        private void Refresh()
        {
            if (GeneratorSystem.Instance == null || generatorShopItemPrefab == null) return;

            var configs = GeneratorSystem.Instance.Configs;
            double totalEarned = StatsTracker.Instance?.TotalPointsEarned ?? 0;

            EnsureItemCount(configs.Count);

            for (int i = 0; i < configs.Count; i++)
            {
                bool unlocked = GeneratorSystem.Instance.CanUnlock(configs[i], totalEarned);
                _items[i].Setup(configs[i], unlocked);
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
                var go = Instantiate(generatorShopItemPrefab, listContainer);
                _items.Add(go.GetComponent<GeneratorShopItem>());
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