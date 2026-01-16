using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEditor;
using UnityEditorInternal;

namespace PlayerPrefsEditor
{
    public class PlayerPrefsEditorWindow : EditorWindow
    {
        private List<PlayerPrefData> _allPrefs = new List<PlayerPrefData>();
        private List<PlayerPrefData> _filteredPrefs = new List<PlayerPrefData>();
        private Vector2 _scrollPos;
        private string _searchString = "";
        private PrefType _filterType = PrefType.String;
        private bool _showFilter = false;
        private bool _autoRefresh = true;
        private float _lastRefreshTime;

        // For editing
        private Dictionary<string, string> _editValues = new Dictionary<string, string>();
        private HashSet<string> _selectedKeys = new HashSet<string>();

        // Innovative features
        private bool _showVisualization = false;
        private string _exportPath = "";
        private string _importJson = "";

        [MenuItem("Tools/PlayerPrefs Editor & Cleaner")]
        public static void ShowWindow()
        {
            var window = GetWindow<PlayerPrefsEditorWindow>("PlayerPrefs Editor");
            window.minSize = new Vector2(600, 400);
        }

        private void OnEnable()
        {
            RefreshData();
        }

        private void OnGUI()
        {
            DrawToolbar();
            DrawSearchAndFilter();
            DrawMainTable();
            DrawBottomPanel();
        }

        private void DrawToolbar()
        {
            EditorGUILayout.BeginHorizontal(EditorStyles.toolbar);
            if (GUILayout.Button("Refresh", EditorStyles.toolbarButton))
                RefreshData();

            _autoRefresh = EditorGUILayout.ToggleLeft("Auto Refresh", _autoRefresh, GUILayout.Width(100));

            EditorGUILayout.Space();

            if (GUILayout.Button("Delete All", EditorStyles.toolbarButton))
            {
                if (EditorUtility.DisplayDialog("Confirm Delete All",
                    "This will delete ALL PlayerPrefs. Make sure to backup first. Continue?",
                    "Yes", "No"))
                {
                    PlayerPrefsManager.DeleteAll();
                    RefreshData();
                }
            }

            if (GUILayout.Button("Backup", EditorStyles.toolbarButton))
            {
                var path = EditorUtility.SaveFilePanel("Save Backup", "", "playerprefs_backup.json", "json");
                if (!string.IsNullOrEmpty(path))
                {
                    var json = PlayerPrefsManager.ExportToJson();
                    System.IO.File.WriteAllText(path, json);
                    EditorUtility.DisplayDialog("Backup Saved", "PlayerPrefs exported to JSON.", "OK");
                }
            }

            if (GUILayout.Button("Session Backup", EditorStyles.toolbarButton))
            {
                PlayerPrefsBackupUtility.CreateSessionBackup();
                EditorUtility.DisplayDialog("Session Backup", "Current PlayerPrefs backed up for this session.", "OK");
            }

            if (PlayerPrefsBackupUtility.HasSessionBackup() && GUILayout.Button("Restore Session", EditorStyles.toolbarButton))
            {
                if (EditorUtility.DisplayDialog("Restore Session Backup",
                    "This will restore PlayerPrefs from the session backup. Continue?",
                    "Yes", "No"))
                {
                    PlayerPrefsBackupUtility.RestoreSessionBackup();
                    RefreshData();
                }
            }

            EditorGUILayout.EndHorizontal();
        }

        private void DrawSearchAndFilter()
        {
            EditorGUILayout.BeginHorizontal();
            _searchString = EditorGUILayout.TextField("Search", _searchString);
            _showFilter = EditorGUILayout.Toggle("Filter", _showFilter, GUILayout.Width(50));
            if (_showFilter)
            {
                _filterType = (PrefType)EditorGUILayout.EnumPopup(_filterType, GUILayout.Width(80));
            }
            EditorGUILayout.EndHorizontal();

            // Innovative: Visualization toggle
            _showVisualization = EditorGUILayout.Toggle("Show Visualization", _showVisualization);
        }

        private void DrawMainTable()
        {
            _scrollPos = EditorGUILayout.BeginScrollView(_scrollPos);

            if (_filteredPrefs.Count == 0)
            {
                EditorGUILayout.HelpBox("No PlayerPrefs found. Try refreshing or check platform implementation.", MessageType.Info);
            }
            else
            {
                // Header
                EditorGUILayout.BeginHorizontal(EditorStyles.toolbar);
                EditorGUILayout.LabelField("Key", EditorStyles.boldLabel, GUILayout.Width(200));
                EditorGUILayout.LabelField("Type", EditorStyles.boldLabel, GUILayout.Width(60));
                EditorGUILayout.LabelField("Value", EditorStyles.boldLabel);
                EditorGUILayout.LabelField("Actions", EditorStyles.boldLabel, GUILayout.Width(100));
                EditorGUILayout.EndHorizontal();

                // Rows
                for (int i = 0; i < _filteredPrefs.Count; i++)
                {
                    DrawPrefRow(_filteredPrefs[i]);
                }
            }

            EditorGUILayout.EndScrollView();
        }

        private void DrawPrefRow(PlayerPrefData pref)
        {
            EditorGUILayout.BeginHorizontal();

            // Checkbox for selection
            bool selected = _selectedKeys.Contains(pref.Key);
            bool newSelected = EditorGUILayout.Toggle(selected, GUILayout.Width(20));
            if (newSelected != selected)
            {
                if (newSelected) _selectedKeys.Add(pref.Key);
                else _selectedKeys.Remove(pref.Key);
            }

            // Key
            EditorGUILayout.LabelField(pref.Key, GUILayout.Width(180));

            // Type
            EditorGUILayout.LabelField(pref.Type.ToString(), GUILayout.Width(60));

            // Value - editable
            string editKey = pref.Key;
            if (!_editValues.ContainsKey(editKey))
                _editValues[editKey] = pref.Value;

            string newValue = EditorGUILayout.TextField(_editValues[editKey]);
            if (newValue != _editValues[editKey])
            {
                _editValues[editKey] = newValue;
            }

            // Actions
            if (GUILayout.Button("Save", GUILayout.Width(40)))
            {
                PlayerPrefsManager.SetValue(pref.Key, _editValues[editKey], pref.Type);
                RefreshData();
            }

            if (GUILayout.Button("Delete", GUILayout.Width(50)))
            {
                PlayerPrefsManager.DeleteKey(pref.Key);
                RefreshData();
            }

            EditorGUILayout.EndHorizontal();

            // Innovative: Visualization
            if (_showVisualization && (pref.Type == PrefType.Int || pref.Type == PrefType.Float))
            {
                float val = pref.Type == PrefType.Int ? int.Parse(pref.Value) : float.Parse(pref.Value);
                EditorGUI.ProgressBar(EditorGUILayout.GetControlRect(false, 10), Mathf.Clamp01(val / 100f), "");
            }
        }

        private void DrawBottomPanel()
        {
            EditorGUILayout.Space();
            EditorGUILayout.LabelField("Bulk Actions", EditorStyles.boldLabel);

            EditorGUILayout.BeginHorizontal();
            if (GUILayout.Button("Delete Selected"))
            {
                foreach (var key in _selectedKeys)
                {
                    PlayerPrefsManager.DeleteKey(key);
                }
                _selectedKeys.Clear();
                RefreshData();
            }

            if (GUILayout.Button("Export Selected to JSON"))
            {
                var selectedPrefs = _allPrefs.Where(p => _selectedKeys.Contains(p.Key)).ToList();
                var dict = new Dictionary<string, object>();
                foreach (var p in selectedPrefs)
                {
                    switch (p.Type)
                    {
                        case PrefType.String: dict[p.Key] = p.Value; break;
                        case PrefType.Int: dict[p.Key] = int.Parse(p.Value); break;
                        case PrefType.Float: dict[p.Key] = float.Parse(p.Value); break;
                    }
                }
                _exportPath = JsonUtility.ToJson(new SerializableDict(dict), true);
                EditorUtility.DisplayDialog("Export", "JSON copied to clipboard.", "OK");
                GUIUtility.systemCopyBuffer = _exportPath;
            }
            EditorGUILayout.EndHorizontal();

            // Import
            EditorGUILayout.LabelField("Import from JSON");
            _importJson = EditorGUILayout.TextArea(_importJson, GUILayout.Height(60));
            if (GUILayout.Button("Import"))
            {
                try
                {
                    PlayerPrefsManager.ImportFromJson(_importJson);
                    RefreshData();
                    EditorUtility.DisplayDialog("Import", "PlayerPrefs imported successfully.", "OK");
                }
                catch (Exception e)
                {
                    EditorUtility.DisplayDialog("Import Error", e.Message, "OK");
                }
            }
        }

        private void RefreshData()
        {
            _allPrefs = PlayerPrefsManager.GetAllPlayerPrefs();
            FilterPrefs();
        }

        private void FilterPrefs()
        {
            _filteredPrefs = _allPrefs.Where(p =>
                (string.IsNullOrEmpty(_searchString) || p.Key.ToLower().Contains(_searchString.ToLower())) &&
                (!_showFilter || p.Type == _filterType)
            ).ToList();
        }

        private void Update()
        {
            if (_autoRefresh && Time.realtimeSinceStartup - _lastRefreshTime > 1f)
            {
                RefreshData();
                _lastRefreshTime = Time.realtimeSinceStartup;
            }
        }

        // Helper for JSON
        [Serializable]
        private class SerializableDict
        {
            public Dictionary<string, object> data;
            public SerializableDict(Dictionary<string, object> d) { data = d; }
        }
    }
}
