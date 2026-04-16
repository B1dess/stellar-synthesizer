using System;
using System.IO;
using UnityEngine;

namespace IdleMerge.Persistence
{
    public static class SaveSystem
    {
        private static string SavePath => Path.Combine(Application.persistentDataPath, "save.json");
        private static string BackupPath => Path.Combine(Application.persistentDataPath, "save_backup.json");

        public static void Save(SaveData data)
        {
            data.lastSaveTime = DateTime.UtcNow.ToString("o");
            string json = JsonUtility.ToJson(data, prettyPrint: true);

            try
            {
                if (File.Exists(SavePath))
                    File.Copy(SavePath, BackupPath, overwrite: true);

                File.WriteAllText(SavePath, json);
                Debug.Log($"[SaveSystem] Saved to {SavePath}");
            }
            catch (Exception e)
            {
                Debug.LogError($"[SaveSystem] Save failed: {e.Message}");
            }
        }

        public static SaveData Load()
        {
            var data = TryLoad(SavePath);
            if (data != null) return data;

            Debug.LogWarning("[SaveSystem] Main save corrupt or missing, trying backup.");
            data = TryLoad(BackupPath);
            if (data != null) return data;

            Debug.Log("[SaveSystem] No save found, starting fresh.");
            return new SaveData();
        }

        private static SaveData TryLoad(string path)
        {
            if (!File.Exists(path)) return null;
            try
            {
                string json = File.ReadAllText(path);
                if (string.IsNullOrWhiteSpace(json)) return null;
                var data = JsonUtility.FromJson<SaveData>(json);
                return data;
            }
            catch (Exception e)
            {
                Debug.LogWarning($"[SaveSystem] Failed to parse {path}: {e.Message}");
                return null;
            }
        }

        public static bool AnySaveExists() =>
            File.Exists(SavePath) || File.Exists(BackupPath);
    }
}