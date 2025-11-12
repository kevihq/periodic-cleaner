# Ephemeral File Manager

[![License: MIT](https://img.shields.io/badge/License-MIT-blue.svg)](LICENSE)
[![.NET](https://img.shields.io/badge/.NET-8.0-purple.svg)](https://dotnet.microsoft.com/download/dotnet/8.0)
[![Platform](https://img.shields.io/badge/Platform-Windows-lightgrey.svg)](https://www.microsoft.com/windows)

A lightweight, open-source Windows productivity utility designed to automate the cleaning of digital clutter. Keep your Downloads, Desktop, and other high-traffic folders organized without lifting a finger!

![Ephemeral File Manager Screenshot](docs/screenshot.png)

## ✨ Features

- **🗂️ Folder Monitoring**: Select specific folders (Downloads, Desktop, Documents, etc.) to monitor
- **⏱️ Age-Based Rules**: Set simple thresholds like "delete files older than 14 days"
- **🎯 Flexible Cleanup Actions**:
  - Move to Recycle Bin (safe, reversible)
  - Move to Archive Folder (organize old files)
  - Delete Permanently (for ultimate cleanup)
- **⚙️ Background Execution**: Runs quietly as a system tray application
- **🔄 Automatic Scheduling**: Cleanup runs at regular intervals (configurable)
- **💡 Minimalist UI**: Simple, intuitive configuration window
- **🔒 Privacy-First**: All data stays local - no telemetry, no cloud

## 🚀 Quick Start

### Download Pre-Built Executable

1. Go to [Releases](../../releases)
2. Download the latest `EphemeralFileManager.exe`
3. Run the executable - no installation required!
4. Right-click the system tray icon to configure

### Build from Source

**Prerequisites:**
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) or higher

**Steps:**

```bash
# Clone the repository
git clone https://github.com/yourusername/ephemeral-file-manager.git
cd ephemeral-file-manager

# Build the solution
dotnet build EphemeralFileManager.sln --configuration Release

# Or create a standalone executable
dotnet publish src/EphemeralFileManager/EphemeralFileManager.csproj \
  --configuration Release \
  --runtime win-x64 \
  --self-contained true \
  -p:PublishSingleFile=true
```

The executable will be in: `src/EphemeralFileManager/bin/Release/net8.0-windows/win-x64/publish/`

## 📖 Usage

### Adding a Monitored Folder

1. Click the **system tray icon** and select "Open"
2. Click **"Add Folder"**
3. Browse and select the folder you want to monitor
4. Set the **age threshold** (e.g., 14 days)
5. Choose a **cleanup action**:
   - **Move to Recycle Bin**: Files are sent to the Recycle Bin (safe)
   - **Move to Archive Folder**: Files are moved to a specified archive location
   - **Delete Permanently**: Files are deleted without recovery (use caution!)
6. Click **"OK"** to save

### Editing or Removing Folders

- **Edit**: Select a folder from the list and click "Edit Selected"
- **Remove**: Select a folder and click "Remove Selected"

### Configuration Storage

Settings are stored in: `%AppData%\EphemeralFileManager\config.json`

## 🛠️ Building & Development

### Project Structure

```
ephemeral-file-manager/
├── src/
│   ├── EphemeralFileManager/          # Main WPF application
│   │   ├── Models/                    # Data models
│   │   ├── Services/                  # Business logic
│   │   ├── ViewModels/                # MVVM ViewModels
│   │   └── Views/                     # UI components
│   └── EphemeralFileManager.Tests/    # Unit tests
├── guidelines/                         # Development guidelines
├── LICENSE                             # MIT License
└── README.md                           # This file
```

### Build Commands

```bash
# Debug build
dotnet build EphemeralFileManager.sln

# Release build
dotnet build EphemeralFileManager.sln --configuration Release

# Run tests
dotnet test EphemeralFileManager.sln

# Create standalone executable (recommended for distribution)
dotnet publish src/EphemeralFileManager/EphemeralFileManager.csproj \
  --configuration Release \
  --runtime win-x64 \
  --self-contained true \
  -p:PublishSingleFile=true

# Create framework-dependent build (smaller, requires .NET installed)
dotnet publish src/EphemeralFileManager/EphemeralFileManager.csproj \
  --configuration Release \
  --runtime win-x64 \
  --self-contained false \
  -p:PublishSingleFile=true
```

## 🤝 Contributing

Contributions are welcome! Whether it's bug reports, feature requests, or code contributions, we appreciate your help.

### How to Contribute

1. **Fork** the repository
2. **Create** a feature branch (`git checkout -b feature/amazing-feature`)
3. **Commit** your changes (`git commit -m 'Add amazing feature'`)
4. **Push** to the branch (`git push origin feature/amazing-feature`)
5. **Open** a Pull Request

### Development Guidelines

- Follow the existing code style (see `/guidelines` for details)
- Write clear, self-documenting code
- Add unit tests for new features
- Keep individual files under 1000 lines
- Update documentation as needed

## 🐛 Known Issues & Limitations

- Currently Windows-only (requires Windows 10 or later)
- Cleanup runs at a fixed 24-hour interval (future versions will allow customization)
- System tray icon requires a placeholder icon file

## 🗺️ Roadmap

- [ ] Customizable cleanup schedules
- [ ] File type filters (e.g., only clean `.tmp` files)
- [ ] Preview mode (see what would be deleted before it happens)
- [ ] Statistics dashboard (files cleaned, space saved)
- [ ] Custom tray icon
- [ ] Startup with Windows option
- [ ] Multiple rule sets per folder
- [ ] Notification system for cleanup events

## 📄 License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.

## 🙏 Acknowledgments

- Built with [.NET 8](https://dotnet.microsoft.com/) and [WPF](https://docs.microsoft.com/en-us/dotnet/desktop/wpf/)
- Inspired by the need to keep digital workspaces clean and organized

## 📧 Contact & Support

- **Issues**: [GitHub Issues](../../issues)
- **Discussions**: [GitHub Discussions](../../discussions)
- **Author**: [Your Name](https://github.com/yourusername)

---

**Star ⭐ this repository if you find it helpful!**