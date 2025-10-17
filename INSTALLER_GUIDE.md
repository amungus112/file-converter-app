# Installer Guide - Creating the FileConverter Windows GUI Installer

This guide explains how to create the traditional Windows GUI installer using Inno Setup.

## What is Inno Setup?

Inno Setup is a free installer creator for Windows programs. It creates professional, wizard-style installers with:
- Visual dialog pages (Welcome, License, Install Location, Progress, Finish)
- Automatic file copying
- Start Menu and Desktop shortcut creation
- Uninstaller registration in Windows Settings
- No PowerShell or command-line interaction for end users

## Prerequisites

### For Building the Installer (Developers Only)

1. **Windows Machine** (Inno Setup runs on Windows only)
2. **.NET 8 SDK** - https://dotnet.microsoft.com/download/dotnet/8.0
3. **Inno Setup 6** - https://jrsoftware.org/isinfo.php
   - Download and run the installer
   - Default installation path: `C:\Program Files (x86)\Inno Setup 6`

## Step-by-Step: Building the Installer

### Option 1: Automated Build (Recommended)

On a Windows machine with PowerShell:

```powershell
# 1. Clone/download the project
git clone <repository-url>
cd FileConverter

# 2. Run the build script
.\build.ps1

# 3. Find the installer
# Output: output\FileConverterSetup.exe
```

The `build.ps1` script will:
1. Restore NuGet packages
2. Publish the application as self-contained for Windows x64
3. Compile the Inno Setup script
4. Create `FileConverterSetup.exe`

### Option 2: Manual Build

If you prefer to build step-by-step:

```powershell
# 1. Publish the .NET application
cd src\FileConverter
dotnet publish `
    --configuration Release `
    --runtime win-x64 `
    --self-contained true `
    --output ..\..\publish

# 2. Open Inno Setup Compiler
# Start Menu → Inno Setup 6 → Inno Setup Compiler

# 3. Open the script
# File → Open → Navigate to installer\FileConverterSetup.iss

# 4. Compile
# Build → Compile (or press Ctrl+F9)

# 5. Find the output
# The installer will be in: output\FileConverterSetup.exe
```

### Option 3: Cross-Platform Development

If you're developing on Linux/macOS:

```bash
# 1. Publish for Windows on Linux/macOS
./build.sh

# 2. Transfer the 'publish' folder to a Windows machine

# 3. On Windows, use Option 2 (Manual Build) starting from step 2
```

## Understanding the Installer Script

The `installer/FileConverterSetup.iss` file configures the entire installer behavior.

### Key Sections

#### [Setup] - Installer Configuration
```pascal
[Setup]
AppName=FileConverter
AppVersion=1.0.0
DefaultDirName={autopf}\FileConverter  ; Program Files
DefaultGroupName=FileConverter          ; Start Menu folder
WizardStyle=modern                      ; Visual wizard style
Compression=lzma2/max                   ; Maximum compression
```

#### [Files] - What to Include
```pascal
[Files]
; Copies all published files
Source: "..\publish\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs

; {app} = Installation directory (usually C:\Program Files\FileConverter)
```

#### [Icons] - Shortcuts
```pascal
[Icons]
; Start Menu
Name: "{group}\FileConverter"; Filename: "{app}\FileConverter.exe"

; Desktop (optional)
Name: "{autodesktop}\FileConverter"; Filename: "{app}\FileConverter.exe"; Tasks: desktopicon

; {group} = Start Menu folder
; {autodesktop} = Desktop folder
```

#### [Tasks] - User Choices
```pascal
[Tasks]
Name: "desktopicon"; Description: "Create desktop icon"
Name: "quicklaunchicon"; Description: "Create Quick Launch icon"
```

#### [Run] - Post-Install Actions
```pascal
[Run]
; Option to launch app after installation
Filename: "{app}\FileConverter.exe"; Flags: postinstall skipifsilent
```

## Customizing the Installer

### Change Application Name/Version

Edit at the top of `FileConverterSetup.iss`:

```pascal
#define MyAppName "YourAppName"
#define MyAppVersion "2.0.0"
```

### Add Custom Pages

In the `[Code]` section:

```pascal
procedure InitializeWizard;
var
  Page: TInputQueryWizardPage;
begin
  Page := CreateInputQueryPage(wpWelcome,
    'Custom Information', 'Please enter your information',
    'Enter your details:');
  Page.Add('Name:', False);
  Page.Add('Email:', False);
end;
```

### Change Installer Colors/Theme

Add to `[Setup]`:

```pascal
WizardImageBackColor=clWhite
WindowShowCaption=yes
WindowStartMaximized=no
```

### Bundle Additional Files

Add to `[Files]`:

```pascal
Source: "extras\*"; DestDir: "{app}\extras"; Flags: ignoreversion recursesubdirs
```

### Create Registry Entries

Add to `[Registry]`:

```pascal
Root: HKCU; Subkey: "Software\MyCompany\FileConverter"; ValueType: string; ValueName: "InstallPath"; ValueData: "{app}"
```

## Installer Wizard Flow

When users run `FileConverterSetup.exe`, they see:

1. **Welcome Page**
   - Title: "Welcome to FileConverter Setup"
   - Info: Brief description
   - Button: "Next >"

2. **License Agreement Page**
   - Shows: `installer/resources/LICENSE.txt`
   - User must accept to continue
   - Button: "I accept the agreement" + "Next >"

3. **Information Page**
   - Shows: `installer/resources/README.txt`
   - Important information for users
   - Button: "Next >"

4. **Select Destination Page**
   - Default: `C:\Program Files\FileConverter`
   - User can change location
   - Shows required space
   - Button: "Next >"

5. **Select Start Menu Folder**
   - Default: "FileConverter"
   - User can change or skip
   - Button: "Next >"

6. **Select Additional Tasks**
   - ☐ Create desktop icon
   - ☐ Create Quick Launch icon
   - Button: "Next >"

7. **Ready to Install**
   - Summary of choices
   - Button: "Install"

8. **Installing**
   - Progress bar
   - File copying status
   - No user interaction needed

9. **Completing Setup**
   - ☐ Launch FileConverter
   - Button: "Finish"

**Total clicks needed: ~7-10 (depending on options)**
**Time: ~30 seconds - 2 minutes**

## Testing the Installer

### Test on Clean VM

1. Create a Windows 10/11 virtual machine
2. **Do NOT install .NET** (testing self-contained works)
3. Copy `FileConverterSetup.exe` to VM
4. Double-click installer
5. Complete wizard
6. Verify:
   - App launches from Start Menu
   - Desktop shortcut works (if selected)
   - File conversions work
   - Uninstaller appears in Windows Settings

### Test Uninstaller

1. Open Windows Settings
2. Navigate to: Apps → Apps & features
3. Find "FileConverter"
4. Click "Uninstall"
5. Verify:
   - All files removed from Program Files
   - Shortcuts removed
   - Registry entries cleaned
   - Application removed from Apps list

## Troubleshooting

### "Inno Setup not found" Error

The build script looks for Inno Setup at:
```
C:\Program Files (x86)\Inno Setup 6\ISCC.exe
```

If installed elsewhere, specify the path:
```powershell
.\build.ps1 -InnoSetupPath "C:\Your\Path\To\ISCC.exe"
```

### Installer Size Too Large

The installer includes:
- .NET 8 Runtime: ~50 MB (required for self-contained)
- Application: ~5 MB
- Dependencies: ~20 MB
- FFmpeg: ~30-50 MB
- **Total: ~100-150 MB compressed**

To reduce size:
1. Enable PublishTrimmed (may break reflection)
2. Use PublishSingleFile (less compatible)
3. Remove unused dependencies
4. Exclude FFmpeg (users must install separately)

**Not recommended** - Users prefer larger installers that "just work"!

### Antivirus Warnings

Unsigned installers may trigger antivirus warnings.

Solutions:
1. **Code Signing Certificate** (production)
   - Purchase from Sectigo, DigiCert, etc.
   - Sign with: `signtool sign /f cert.pfx FileConverterSetup.exe`
   
2. **Submit to Antivirus Vendors**
   - Upload to VirusTotal
   - Submit to Microsoft Defender
   - Report false positive

3. **Build Reputation**
   - Consistent releases
   - Many downloads
   - Positive user feedback

### Installer Fails to Run

**Admin Rights Required**

By default, the installer requires admin rights to install to Program Files.

To allow non-admin installation:

```pascal
[Setup]
PrivilegesRequired=lowest
DefaultDirName={autopf}\FileConverter  ; Change to {userpf} for user folder
```

### Files Not Included

Ensure files exist in `publish` folder before compiling:

```powershell
# Check published files
dir publish
dir publish\libs
dir publish\libs\ffmpeg
```

If missing:
1. Run `dotnet publish` again
2. Check `.csproj` file settings
3. Verify ItemGroup includes

## Inno Setup Documentation

Official documentation: https://jrsoftware.org/ishelp/

Key topics:
- [Setup] section: https://jrsoftware.org/ishelp/topic_setupsection.htm
- [Files] section: https://jrsoftware.org/ishelp/topic_filessection.htm
- [Icons] section: https://jrsoftware.org/ishelp/topic_iconssection.htm
- Pascal Scripting: https://jrsoftware.org/ishelp/topic_scriptintro.htm

## Advanced: Silent Installation

Users can run the installer silently:

```cmd
FileConverterSetup.exe /SILENT
```

Or very silent (no UI at all):

```cmd
FileConverterSetup.exe /VERYSILENT /SUPPRESSMSGBOXES
```

Specify install directory:

```cmd
FileConverterSetup.exe /DIR="D:\MyApps\FileConverter" /SILENT
```

This is useful for IT administrators deploying to multiple machines.

## Summary

The Inno Setup installer provides:
- ✅ Traditional Windows GUI wizard
- ✅ Professional appearance
- ✅ No PowerShell/command-line needed
- ✅ Self-contained .NET bundling
- ✅ Automatic dependency handling
- ✅ Start Menu integration
- ✅ Proper uninstaller
- ✅ Windows Settings integration
- ✅ Works on fresh Windows with no prerequisites

Users simply:
1. Double-click `FileConverterSetup.exe`
2. Click "Next" through wizard
3. Application ready to use!

---

For questions or issues with the installer, refer to:
- Main README: [README.md](README.md)
- Quick Start: [QUICKSTART.md](QUICKSTART.md)
- Inno Setup Help: https://jrsoftware.org/ishelp/
