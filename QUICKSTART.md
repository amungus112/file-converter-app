# Quick Start Guide

## For End Users (Installing FileConverter)

### 1. Download
Download `FileConverterSetup.exe` from the releases page.

### 2. Install
Double-click `FileConverterSetup.exe`:

```
1. Welcome Screen → Click "Next"
2. License Agreement → Read and click "I accept" → Click "Next"
3. Select Destination → Choose folder (default: C:\Program Files\FileConverter) → Click "Next"
4. Select Components → Choose shortcuts (Desktop, Quick Launch) → Click "Next"
5. Ready to Install → Click "Install"
6. Installing → Wait for progress bar to complete
7. Completed → Check "Launch FileConverter" → Click "Finish"
```

### 3. Use the Application
- Application launches automatically or find it in Start Menu
- Click "Browse..." to select a file
- Choose output format from dropdown
- Click "Convert File"
- Done! Your converted file is saved

### 4. Uninstall (if needed)
- Open Windows Settings → Apps → Apps & features
- Find "FileConverter" in the list
- Click "Uninstall"
- Follow the uninstall wizard

---

## For Developers (Building the Installer)

### Prerequisites
1. Install .NET 8 SDK: https://dotnet.microsoft.com/download/dotnet/8.0
2. Install Inno Setup 6: https://jrsoftware.org/isinfo.php
3. Install Git (optional): https://git-scm.com/

### Build Steps (Windows)

```powershell
# Clone repository
git clone <repository-url>
cd FileConverter

# Build and create installer
.\build.ps1

# Output: output\FileConverterSetup.exe
```

### Build Steps (Linux/macOS)

```bash
# Clone repository
git clone <repository-url>
cd FileConverter

# Publish for Windows
./build.sh

# Transfer 'publish' folder to Windows machine
# On Windows, install Inno Setup and compile:
# Open installer\FileConverterSetup.iss in Inno Setup → Compile
```

### Quick Test

```powershell
# After building, test the installer:
.\output\FileConverterSetup.exe

# Or test the published app directly:
.\publish\FileConverter.exe
```

---

## Architecture Overview

```
User Experience Flow:
┌─────────────────────────────────────────────┐
│  User double-clicks FileConverterSetup.exe  │
└───────────────┬─────────────────────────────┘
                │
                ▼
┌─────────────────────────────────────────────┐
│     Inno Setup GUI Wizard Opens             │
│  ┌────────────────────────────────────┐    │
│  │  Welcome Page                       │    │
│  │  ├─ License Agreement               │    │
│  │  ├─ Install Location                │    │
│  │  ├─ Shortcuts Selection             │    │
│  │  ├─ Installation Progress           │    │
│  │  └─ Completion Page                 │    │
│  └────────────────────────────────────┘    │
└───────────────┬─────────────────────────────┘
                │
                ▼
┌─────────────────────────────────────────────┐
│  Files Copied to Program Files              │
│  ├─ FileConverter.exe                       │
│  ├─ .NET 8 Runtime DLLs (self-contained)   │
│  ├─ ImageSharp DLLs                        │
│  ├─ Magick.NET DLLs + native binaries      │
│  ├─ iTextSharp DLLs                        │
│  ├─ DocX DLLs                              │
│  ├─ FFmpeg binaries                        │
│  └─ All dependencies                       │
└───────────────┬─────────────────────────────┘
                │
                ▼
┌─────────────────────────────────────────────┐
│  Integration with Windows                   │
│  ├─ Start Menu shortcut created            │
│  ├─ Desktop shortcut (optional)            │
│  ├─ Registry entries added                 │
│  └─ Uninstaller registered                 │
└───────────────┬─────────────────────────────┘
                │
                ▼
┌─────────────────────────────────────────────┐
│  User clicks "Finish" in wizard             │
│  FileConverter launches from Start Menu     │
│  Ready to convert files!                    │
└─────────────────────────────────────────────┘
```

---

## Key Features

### ✅ GUI Installer
- Traditional Windows installer experience
- Visual wizard with progress bars
- No PowerShell or command-line needed
- Familiar Windows dialogs

### ✅ Self-Contained
- .NET 8 runtime fully bundled
- No prerequisites needed
- Works on fresh Windows 10/11
- ~100-150 MB installer size

### ✅ All Dependencies Bundled
- FFmpeg for media conversion
- ImageSharp for images
- Magick.NET for advanced operations
- iTextSharp for PDFs
- DocX for Word documents
- VC++ redistributables

### ✅ Professional Integration
- Program Files installation
- Start Menu shortcuts
- Optional desktop/quick launch icons
- Proper uninstaller
- Windows Settings integration

### ✅ User-Friendly
- Double-click to install
- Click through wizard
- No technical knowledge required
- Works immediately after installation

---

## File Size Expectations

| Component | Size |
|-----------|------|
| .NET 8 Runtime (self-contained) | ~50 MB |
| Application code | ~5 MB |
| ImageSharp + Magick.NET | ~15 MB |
| iTextSharp + DocX | ~5 MB |
| FFmpeg binaries | ~30-50 MB |
| Other dependencies | ~10 MB |
| **Total (compressed)** | **~50-150 MB** |

This is normal for self-contained applications. The benefit is users don't need to install anything else!

---

## Testing Checklist

Before releasing, test on a clean Windows VM:

- [ ] .NET is NOT pre-installed on the VM
- [ ] Double-click FileConverterSetup.exe
- [ ] Installer GUI opens (no command line)
- [ ] Click through wizard (Welcome → License → Location → Install)
- [ ] Installation progress shows
- [ ] Shortcuts created (Start Menu, Desktop if selected)
- [ ] Application launches from Start Menu
- [ ] Convert an image file (e.g., PNG to JPG)
- [ ] Convert a document file (e.g., TXT to PDF)
- [ ] Check Windows Settings → Apps → Apps & features
- [ ] FileConverter appears in the list
- [ ] Run uninstaller
- [ ] All files and shortcuts removed
- [ ] Registry entries cleaned up

---

## Troubleshooting

### Installer won't run
- **Antivirus blocking**: Temporarily disable or add exception
- **Insufficient permissions**: Right-click → "Run as administrator"
- **Corrupted download**: Re-download the installer

### Application won't launch
- **Check Start Menu**: Should be in "FileConverter" folder
- **Desktop shortcut**: If selected during install
- **Manual launch**: Navigate to C:\Program Files\FileConverter\FileConverter.exe

### Conversion errors
- **Unsupported format**: Check the supported formats list
- **File access**: Ensure you have read/write permissions
- **Disk space**: Check available disk space

### Build errors
- **dotnet not found**: Install .NET 8 SDK
- **Inno Setup not found**: Install Inno Setup 6
- **Path issues**: Check build script paths

---

## Next Steps

After installation:
1. ✅ Launch FileConverter from Start Menu
2. ✅ Try converting a sample file
3. ✅ Explore different format options
4. ✅ Check the output files
5. ✅ Enjoy converting files!

Need help? Check the main [README.md](README.md) for detailed documentation.
