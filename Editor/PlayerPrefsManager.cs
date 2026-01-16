using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
#if UNITY_EDITOR_WIN
using Microsoft.Win32;
#endif

namespace PlayerPrefsEditor
{
    public enum PrefType
    {
        String,
        Int,
        Float
    }

    public struct PlayerPrefData
    {
        public string Key;
        public string Value;
        public PrefType Type;

        public PlayerPrefData(string key, string value, PrefType type)
        {
            Key = key;
            Value = value;
            Type = type;
        }
    }

    public static class PlayerPrefsManager
    {
        private static IPlatformPlayerPrefs _platformImpl;

        static PlayerPrefsManager()
        {
#if UNITY_EDITOR_WIN
                _platformImpl = new WindowsPlayerPrefs();
#elif UNITY_EDITOR_OSX
                _platformImpl = new MacPlayerPrefs();
#elif UNITY_EDITOR_LINUX
                _platformImpl = new LinuxPlayerPrefs();
#else
            _platformImpl = new FallbackPlayerPrefs();
#endif
        }

        public static List<PlayerPrefData> GetAllPlayerPrefs()
        {
            return _platformImpl.GetAllPlayerPrefs();
        }

        public static void SetValue(string key, string value, PrefType type)
        {
            switch (type)
            {
                case PrefType.String:
                    PlayerPrefs.SetString(key, value);
                    break;
                case PrefType.Int:
                    if (int.TryParse(value, out int intVal))
                        PlayerPrefs.SetInt(key, intVal);
                    break;
                case PrefType.Float:
                    if (float.TryParse(value, out float floatVal))
                        PlayerPrefs.SetFloat(key, floatVal);
                    break;
            }
            PlayerPrefs.Save();
        }

        public static void DeleteKey(string key)
        {
            PlayerPrefs.DeleteKey(key);
            PlayerPrefs.Save();
        }

        public static void DeleteAll()
        {
            PlayerPrefs.DeleteAll();
            PlayerPrefs.Save();
        }

        public static string ExportToJson()
        {
            var prefs = GetAllPlayerPrefs();
            var dict = new Dictionary<string, object>();
            foreach (var pref in prefs)
            {
                switch (pref.Type)
                {
                    case PrefType.String:
                        dict[pref.Key] = pref.Value;
                        break;
                    case PrefType.Int:
                        dict[pref.Key] = int.Parse(pref.Value);
                        break;
                    case PrefType.Float:
                        dict[pref.Key] = float.Parse(pref.Value);
                        break;
                }
            }
            return JsonUtility.ToJson(new SerializableDictionary(dict), true);
        }

        public static void ImportFromJson(string json)
        {
            var serializable = JsonUtility.FromJson<SerializableDictionary>(json);
            if (serializable != null && serializable.data != null)
            {
                foreach (var kvp in serializable.data)
                {
                    var value = kvp.Value;
                    if (value is string)
                        PlayerPrefs.SetString(kvp.Key, (string)value);
                    else if (value is long)
                        PlayerPrefs.SetInt(kvp.Key, (int)(long)value);
                    else if (value is double)
                        PlayerPrefs.SetFloat(kvp.Key, (float)(double)value);
                }
                PlayerPrefs.Save();
            }
        }

        // Helper class for JSON serialization
        [Serializable]
        private class SerializableDictionary
        {
            public Dictionary<string, object> data;

            public SerializableDictionary(Dictionary<string, object> data)
            {
                this.data = data;
            }
        }
    }

    public interface IPlatformPlayerPrefs
    {
        List<PlayerPrefData> GetAllPlayerPrefs();
    }

    // Platform implementations would go here, but for brevity, using fallback
    public class FallbackPlayerPrefs : IPlatformPlayerPrefs
    {
        public List<PlayerPrefData> GetAllPlayerPrefs()
        {
            // Note: Unity doesn't provide a way to enumerate all PlayerPrefs directly.
            // This is a limitation. In a real implementation, you'd need platform-specific code.
            // For now, return empty list. Users would need to know keys in advance.
            Debug.LogWarning("Enumerating all PlayerPrefs is not supported in this fallback implementation. Please implement platform-specific code.");
            return new List<PlayerPrefData>();
        }
    }

    public class WindowsPlayerPrefs : IPlatformPlayerPrefs
    {
        public List<PlayerPrefData> GetAllPlayerPrefs()
        {
            var result = new List<PlayerPrefData>();
            try
            {
                // Unity stores PlayerPrefs in registry under HKCU\Software\Unity\UnityEditor\[CompanyName]\[ProductName]
                // We need to get CompanyName and ProductName from PlayerSettings
                string companyName = UnityEditor.PlayerSettings.companyName;
                string productName = UnityEditor.PlayerSettings.productName;

                if (string.IsNullOrEmpty(companyName) || string.IsNullOrEmpty(productName))
                {
                    Debug.LogWarning("Company Name or Product Name not set in Player Settings. Cannot read PlayerPrefs.");
                    return result;
                }

                string regPath = $"Software\\Unity\\UnityEditor\\{companyName}\\{productName}";

                Microsoft.Win32.RegistryKey key = Microsoft.Win32.Registry.CurrentUser.OpenSubKey(regPath);
                if (key != null)
                {
                    foreach (string valueName in key.GetValueNames())
                    {
                        object value = key.GetValue(valueName);
                        PrefType type = DetermineType(value);
                        result.Add(new PlayerPrefData(valueName, value.ToString(), type));
                    }
                    key.Close();
                }
            }
            catch (Exception e)
            {
                Debug.LogError($"Error reading PlayerPrefs from registry: {e.Message}");
            }
            return result;
        }

        private PrefType DetermineType(object value)
        {
            if (value is int) return PrefType.Int;
            if (value is float) return PrefType.Float;
            return PrefType.String; // Default to string
        }
    }

    public class MacPlayerPrefs : IPlatformPlayerPrefs
    {
        public List<PlayerPrefData> GetAllPlayerPrefs()
        {
            // Implement plist reading for Mac
            return new List<PlayerPrefData>();
        }
    }

    public class LinuxPlayerPrefs : IPlatformPlayerPrefs
    {
        public List<PlayerPrefData> GetAllPlayerPrefs()
        {
            // Implement for Linux
            return new List<PlayerPrefData>();
        }
    }
}
