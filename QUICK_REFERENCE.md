# Quick Reference Card

## Quick Commands

### Building

```powershell
# Build everything (Windows)
.\build.ps1

# Publish only (Linux/macOS/Windows)
./build.sh  # or .\build.sh on PowerShell

# Download FFmpeg binaries
.\download-ffmpeg.ps1

# Manual dotnet commands
dotnet restore
dotnet build --configuration Release
dotnet publish --configuration Release --runtime win-x64 --self-contained true --output publish
```

### Testing

```powershell
# Quick test build
dotnet build

# Quick test run (after publish)
.\publish\FileConverter.exe

# Run automated tests
.\TESTING.md  # See testing guide
```

### File Locations

| Item | Location |
|------|----------|
| Main app | `src/FileConverter/` |
| Source code | `MainForm.cs`, `Program.cs` |
| Project file | `FileConverter.csproj` |
| Installer script | `installer/FileConverterSetup.iss` |
| Published files | `publish/` (generated) |
| Final installer | `output/FileConverterSetup.exe` (generated) |
| FFmpeg binaries | `src/FileConverter/libs/ffmpeg/` |

## User Quick Start

### Installation
1. Download `FileConverterSetup.exe`
2. Double-click installer
3. Click "Next" through wizard
4. Launch from Start Menu

### Usage
1. Open FileConverter from Start Menu
2. Click "Browse..." → Select file
3. Choose output format from dropdown
4. Click "Convert File"
5. Done! File saved in same folder

### Uninstallation
- **Option 1:** Windows Settings → Apps → FileConverter → Uninstall
- **Option 2:** Start Menu → FileConverter → Uninstall

## Developer Quick Start

### First Time Setup

```powershell
# 1. Clone repository
git clone <repo-url>
cd FileConverter

# 2. Restore dependencies
dotnet restore

# 3. Download FFmpeg (optional)
.\download-ffmpeg.ps1

# 4. Build
.\build.ps1
```

### Daily Development

```powershell
# Edit code
code .  # or your editor

# Build and test
dotnet build
# Test manually or write unit tests

# Create installer
.\build.ps1
```

## Inno Setup Quick Reference

### Common Modifications

**Change version:**
```pascal
#define MyAppVersion "1.0.1"
```

**Change app name:**
```pascal
#define MyAppName "MyApp"
```

**Add file:**
```pascal
[Files]
Source: "myfile.txt"; DestDir: "{app}"
```

**Add shortcut:**
```pascal
[Icons]
Name: "{group}\MyShortcut"; Filename: "{app}\MyApp.exe"
```

**Add registry key:**
```pascal
[Registry]
Root: HKLM; Subkey: "Software\MyCompany"; ValueType: string; ValueName: "Key"; ValueData: "Value"
```

### Compile Installer

```powershell
# Automatic
.\build.ps1

# Manual
"C:\Program Files (x86)\Inno Setup 6\ISCC.exe" installer\FileConverterSetup.iss
```

## Common Issues & Solutions

### Build Errors

| Error | Solution |
|-------|----------|
| `dotnet: command not found` | Install .NET 8 SDK |
| `NETSDK1100` | Add `<EnableWindowsTargeting>true</EnableWindowsTargeting>` |
| `Icon error` | Remove or fix icon file |
| `Package vulnerabilities` | Update packages or ignore warnings |

### Installer Errors

| Error | Solution |
|-------|----------|
| `ISCC.exe not found` | Install Inno Setup 6 |
| `Files not found` | Run `dotnet publish` first |
| `Installer too large` | Normal for self-contained apps |

### Runtime Errors

| Error | Solution |
|-------|----------|
| `.NET not found` | Use self-contained publish |
| `DLL not found` | Ensure all files in publish output |
| `Permission denied` | Run installer as admin |

## Project Metrics

- **Lines of Code:** ~350 (C#)
- **Files:** ~20 (excluding dependencies)
- **Documentation Pages:** 8
- **Build Output:** ~220 MB
- **Installer Size:** ~100-150 MB
- **Dependencies:** 471 DLLs
- **Target:** Windows 10/11 x64

## Important Paths

### Constants (Inno Setup)

| Constant | Meaning | Example |
|----------|---------|---------|
| `{app}` | Install directory | `C:\Program Files\FileConverter` |
| `{autopf}` | Program Files | `C:\Program Files` |
| `{group}` | Start Menu folder | `C:\ProgramData\...\FileConverter` |
| `{autodesktop}` | Desktop | `C:\Users\...\Desktop` |
| `{userdocs}` | Documents | `C:\Users\...\Documents` |

### .NET Publish Settings

```xml
<RuntimeIdentifier>win-x64</RuntimeIdentifier>
<SelfContained>true</SelfContained>
<PublishSingleFile>false</PublishSingleFile>
<PublishTrimmed>false</PublishTrimmed>
<EnableWindowsTargeting>true</EnableWindowsTargeting>
```

## Package Versions

```xml
<PackageReference Include="SixLabors.ImageSharp" Version="3.1.5" />
<PackageReference Include="Magick.NET-Q16-AnyCPU" Version="14.1.0" />
<PackageReference Include="iTextSharp.LGPLv2.Core" Version="3.3.8" />
<PackageReference Include="DocX" Version="2.5.0" />
<PackageReference Include="Xabe.FFmpeg" Version="5.2.6" />
```

## Silent Install Options

```batch
FileConverterSetup.exe /SILENT                    # Silent with progress
FileConverterSetup.exe /VERYSILENT                # Completely silent
FileConverterSetup.exe /SUPPRESSMSGBOXES          # No message boxes
FileConverterSetup.exe /DIR="C:\MyPath"           # Custom directory
FileConverterSetup.exe /GROUP="MyFolder"          # Custom Start Menu folder
FileConverterSetup.exe /NOICONS                   # No shortcuts
FileConverterSetup.exe /TASKS="!desktopicon"      # Skip desktop icon
```

## Git Commands

```bash
# Check status
git status

# Stage changes
git add .

# Commit
git commit -m "Description"

# Push
git push origin branch-name

# Create release tag
git tag -a v1.0.0 -m "Version 1.0.0"
git push origin v1.0.0
```

## Documentation Map

- **README.md** → Project overview, features
- **QUICKSTART.md** → Quick start for users and developers
- **INSTALLER_GUIDE.md** → Detailed Inno Setup guide
- **DEPLOYMENT.md** → Deployment strategies
- **CONTRIBUTING.md** → How to contribute
- **TESTING.md** → Testing procedures
- **PROJECT_SUMMARY.md** → Complete project summary
- **QUICK_REFERENCE.md** → This file

## Support Resources

- **GitHub Issues:** Bug reports, feature requests
- **Documentation:** All `.md` files in root
- **Inno Setup Help:** https://jrsoftware.org/ishelp/
- **.NET Docs:** https://docs.microsoft.com/dotnet/

## Checklist: Before Release

- [ ] Update version in `.csproj`
- [ ] Update version in `.iss`
- [ ] Update CHANGELOG
- [ ] Run full test suite
- [ ] Test on clean VM
- [ ] Build installer
- [ ] Scan with antivirus
- [ ] Create Git tag
- [ ] Upload to releases
- [ ] Update documentation

## Emergency Commands

```powershell
# Clean everything and restart
git clean -fdx  # WARNING: Deletes all untracked files!
dotnet restore
.\build.ps1

# Reset to last commit
git reset --hard HEAD

# Check what will be deleted
git clean -fdxn  # Dry run
```

## Performance Benchmarks

- **Build time:** ~30-60 seconds
- **Installer compile:** ~10-30 seconds
- **Install time:** ~30 seconds - 2 minutes
- **App startup:** < 3 seconds
- **Small conversion:** < 5 seconds
- **Installer size:** 100-150 MB
- **Installed size:** ~220 MB

---

**Quick Help:** Run `.\build.ps1` and follow prompts!

**More Info:** See [README.md](README.md) for complete documentation.
