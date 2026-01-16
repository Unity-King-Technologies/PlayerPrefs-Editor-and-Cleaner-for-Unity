# PlayerPrefs Editor & Cleaner for Unity

A high-level, powerful Unity Editor tool to **inspect, edit, and clean PlayerPrefs data**. Provides a full-featured, safe interface for developers and testers to manage saved game data, including high scores, settings, and progression values, without digging into OS files or code.

---

## Overview

PlayerPrefs in Unity are convenient but **hidden from view** in the editor. Accessing, modifying, or clearing them usually requires:

- Searching for keys in code
- Using OS-specific editors (Registry on Windows, plist files on Mac)
- Risking accidental data loss

**PlayerPrefs Editor & Cleaner** solves these pain points by offering a **centralized, high-level Editor window** for:

- Viewing all PlayerPrefs keys and values
- Editing values on the fly
- Deleting individual keys or clearing all
- Safe operations with undo and warnings

This tool is designed for **game developers, QA testers, and technical artists** to streamline save/load testing workflows.

---

## Problem Statement

### Common Issues
- PlayerPrefs are hidden at runtime
- Debugging save/load issues is slow and tedious
- Manual deletion or edits require platform-specific steps
- Risk of corrupting save data or losing progression unintentionally

---

## Solution

A **high-level Editor window** that:

- Lists all PlayerPrefs keys and values for the active project
- Allows inline editing
- Enables selective deletion or "Delete All"
- Supports multiple platforms (Windows, Mac, Linux)
- Optional **session backup** before clearing for extra safety

---

## Key Features

### Full PlayerPrefs Browser
- Displays **all saved keys and values**
- Type-filtering (string, int, float)
- Search and sort functionality
- Clear hierarchy / table view

### Editing & Updating
- Inline editing of values
- Immediate write-back to PlayerPrefs
- Safe type validation (int/float/string)
- Bulk editing with selection checkboxes

### Safe Deletion
- Delete single key or multiple selections
- "Delete All" with confirmation
- Optional backup before deletion

### Cross-Platform Support
- Works with Windows Registry, Mac plist, Linux
- Handles platform-specific PlayerPrefs storage

### High-Level Editor UI
- Dockable Editor window
- Modern table/grid view
- Clear labels, buttons, and tooltips
- Undo support for accidental changes
- Color-coded value types for quick identification

### Developer & QA Utilities
- Quick reset for testing
- Inspect save data without recompiling
- Supports debugging multiple save states
- **Innovative Features:**
  - Export/Import PlayerPrefs to/from JSON for easy sharing and backup
  - Visual progress bars for numerical values
  - Bulk operations on selected items
  - Session-based backups for quick rollback
  - Auto-refresh for real-time monitoring

---

## Use Cases

### Game Developers
- Rapidly test save/load mechanics
- Adjust high scores or in-game settings for debugging
- Ensure progression systems work as intended

### QA & Testing Teams
- Reset PlayerPrefs between test sessions
- Validate save/load edge cases
- Reproduce user-reported issues efficiently

### Technical Artists / R&D
- Inspect PlayerPrefs for prototyping
- Safely tweak variables for scene setups

---

## Technical Architecture

### Folder Structure
```

Editor/
├── PlayerPrefsEditorWindow.cs
├── PlayerPrefsManager.cs
├── PlayerPrefsBackupUtility.cs
├── UI/
│   ├── TableView.cs
│   ├── SearchFilter.cs
│   └── Toolbar.cs
└── Utilities/
├── PlatformPlayerPrefs.cs
└── TypeValidator.cs

```

### Core Components

#### Editor Window
- Dockable `EditorWindow`
- High-level table view of all keys
- Inline editing and filtering

#### PlayerPrefs Manager
- Platform-agnostic access
- Safe read/write of string, int, float
- Supports bulk operations

#### Backup Utility
- Optional session backups before deletion
- Stores temporary copy of PlayerPrefs
- Enables rollback if required

#### UI Utilities
- Search, filter, and sorting
- Type-based coloring
- Buttons for Delete, Delete All, Refresh

---

## Installation

### Manual Installation
1. Clone or download the repository
2. Copy it into your project:
```

Assets/Editor/PlayerPrefsEditor/

```
3. Open Unity
4. Access the tool:
```

Tools → PlayerPrefs Editor & Cleaner

```

---

## Performance & Safety

- Editor-only execution; no runtime overhead
- Optimized for large PlayerPrefs sets
- Undo support integrated
- Optional backup for "Delete All" actions
- Non-destructive workflow with warnings

---

## Compatibility

- Unity 2020 LTS and above
- Windows / Mac / Linux
- Supports both Built-in and Scriptable Render Pipelines
- Works alongside version control systems (Git, Perforce)

---

## Disclaimer

- **Backup your PlayerPrefs before critical deletion** — while the tool provides optional backup and session restore features, accidental loss of data is still possible. Use with caution.
- Only intended for **development and testing environments**. Do not use this tool in production builds, as it may interfere with live game data.
- Always verify changes before applying to live game data. The tool includes safety features like confirmations, but user error can still occur.
- **Innovative features like JSON export/import are provided for convenience**, but ensure JSON data is from trusted sources to avoid data corruption.
- The tool reads from platform-specific storage (e.g., Windows Registry), which may require appropriate permissions. If issues arise, check your system's security settings.
- This tool is provided "as is" under the MIT License. Use at your own risk.

---

## 🤝 Contributing

Contributions are welcome:
- UI/UX improvements
- Performance optimization
- Cross-platform enhancements
- Bug fixes and new features

Fork the repo and submit a pull request with proper documentation.

---

## License

MIT License  
Free to use, modify, and distribute in both personal and commercial projects.

---

## Why This Tool Matters

PlayerPrefs Editor & Cleaner exists because **managing hidden save data should not be a headache**.  
It empowers developers and QA teams to:

> *Inspect, edit, and clean PlayerPrefs safely and efficiently.*

---

## Support & Feedback

Open an issue in the repository for bug reports, feature requests, or feedback.  
Happy and safe testing
