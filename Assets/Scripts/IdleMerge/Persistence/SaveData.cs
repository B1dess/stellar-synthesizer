using System;
using System.Collections.Generic;

namespace IdleMerge.Persistence
{
    [Serializable]
    public class SaveData
    {
        public double points;
        public List<SavedGenerator> generators = new();
        public List<string> purchasedUpgradeIds = new();
        public List<string> unlockedGeneratorIds = new();
        public PrestigeSaveData prestige = new();
        public StatsSaveData stats = new();
        public SettingsSaveData settings = new();
        public string lastSaveTime;
    }

    [Serializable]
    public class SavedGenerator
    {
        public string configId;
        public int mergeLevel;
        public float posX;
        public float posY;
    }

    [Serializable]
    public class PrestigeSaveData
    {
        public int prestigeCount;
    }

    [Serializable]
    public class StatsSaveData
    {
        public double totalPointsEarned;
        
        public double totalPointsEarnedSinceLastPrestige;
        
        public bool prestigeProgressTracked = true;

        public int generatorsBought;
        public int mergeCount;
        public int upgradesBought;
        public int prestigeCount;
        public double totalPlayTimeSeconds;
    }

    [Serializable]
    public class SettingsSaveData
    {
        public string language = "en";
        public string numberFormat = "normal";
    }
}