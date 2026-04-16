using System;
using UnityEngine;

namespace IdleMerge.Core
{
    public class PointsManager : MonoBehaviour
    {
        public static PointsManager Instance { get; private set; }

        public double Points { get; private set; }
        public double IncomePerSecond { get; private set; }

        public static event Action<double> OnPointsChanged;
        public static event Action<double> OnIncomeChanged;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
        }

        private void Update()
        {
            if (IncomePerSecond <= 0) return;

            double earned = IncomePerSecond * Time.deltaTime;
            Points += earned;
            OnPointsChanged?.Invoke(Points);

            Systems.StatsTracker.Instance?.OnPointsEarned(earned);
        }

        public void SetPoints(double value)
        {
            Points = Math.Max(0, value);
            OnPointsChanged?.Invoke(Points);
        }

        public void AddPoints(double amount)
        {
            if (amount <= 0) return;
            Points += amount;
            OnPointsChanged?.Invoke(Points);
            Systems.StatsTracker.Instance?.OnPointsEarned(amount);
        }

        public bool TrySpend(double amount)
        {
            if (Points < amount) return false;
            Points -= amount;
            OnPointsChanged?.Invoke(Points);
            return true;
        }

        public void SetIncomePerSecond(double value)
        {
            IncomePerSecond = Math.Max(0, value);
            OnIncomeChanged?.Invoke(IncomePerSecond);
        }
    }
}