using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEditor;

namespace PlayerPrefsEditor
{
    public static class PlayerPrefsBackupUtility
    {
        private static string _sessionBackupPath;
        private static Dictionary<string, string> _sessionBackup;

        static PlayerPrefsBackupUtility()
        {
            _sessionBackupPath = Path.Combine(Application.temporaryCachePath, "PlayerPrefsSessionBackup.json");
            _sessionBackup = new Dictionary<string, string>();
        }

        public static void CreateSessionBackup()
        {
            var prefs = PlayerPrefsManager.GetAllPlayerPrefs();
            _sessionBackup.Clear();
            foreach (var pref in prefs)
            {
                _sessionBackup[pref.Key] = $"{pref.Type}:{pref.Value}";
            }

            var json = JsonUtility.ToJson(new SerializableBackup(_sessionBackup), true);
            File.WriteAllText(_sessionBackupPath, json);
            Debug.Log("Session backup created.");
        }

        public static void RestoreSessionBackup()
        {
            if (!File.Exists(_sessionBackupPath))
            {
                Debug.LogWarning("No session backup found.");
                return;
            }

            var json = File.ReadAllText(_sessionBackupPath);
            var backup = JsonUtility.FromJson<SerializableBackup>(json);
            if (backup != null && backup.data != null)
            {
                foreach (var kvp in backup.data)
                {
                    var parts = kvp.Value.Split(':');
                    if (parts.Length == 2)
                    {
                        PrefType type = (PrefType)Enum.Parse(typeof(PrefType), parts[0]);
                        PlayerPrefsManager.SetValue(kvp.Key, parts[1], type);
                    }
                }
                Debug.Log("Session backup restored.");
            }
        }

        public static bool HasSessionBackup()
        {
            return File.Exists(_sessionBackupPath);
        }

        [Serializable]
        private class SerializableBackup
        {
            public Dictionary<string, string> data;
            public SerializableBackup(Dictionary<string, string> d) { data = d; }
        }
    }
}
