# Testing Guide

Comprehensive testing procedures for FileConverter.

## Testing Levels

### 1. Development Testing
Quick tests during development to verify functionality.

### 2. Pre-Release Testing
Thorough testing before creating a release.

### 3. User Acceptance Testing
Final validation on clean systems.

## Development Testing

### Build Test
```powershell
# Verify the project builds without errors
dotnet build --configuration Debug
```

Expected: Build succeeded, 0 errors

### Publish Test
```powershell
# Verify self-contained publish works
dotnet publish --configuration Release --runtime win-x64 --self-contained true --output test-publish
```

Expected: 
- Publish succeeded
- test-publish folder contains ~471 DLLs
- FileConverter.exe present

### Quick Run Test
```powershell
# Test the published application
.\test-publish\FileConverter.exe
```

Expected:
- Application launches
- GUI displays correctly
- No crashes

## Functional Testing

### GUI Tests

#### Test: Application Launch
1. Run FileConverter.exe
2. Window appears with title "FileConverter - Universal File Converter"
3. All controls visible (buttons, labels, text boxes, dropdown)

**Pass Criteria:** Application launches without errors, UI fully visible

#### Test: File Selection
1. Click "Browse..." button
2. File dialog opens
3. Select any file
4. File path appears in text box
5. "Convert File" button becomes enabled

**Pass Criteria:** File browser works, selected file displays

#### Test: Format Selection
1. Click output format dropdown
2. All formats listed:
   - PDF Document (.pdf)
   - PNG Image (.png)
   - JPEG Image (.jpg)
   - BMP Image (.bmp)
   - GIF Image (.gif)
   - TIFF Image (.tiff)
   - Word Document (.docx)
   - Text File (.txt)
   - MP4 Video (.mp4)
   - MP3 Audio (.mp3)
   - AVI Video (.avi)
   - WAV Audio (.wav)
3. Select any format

**Pass Criteria:** Dropdown works, all formats present

### Conversion Tests

#### Test: Image to Image Conversion
1. Select a PNG image file
2. Choose "JPEG Image (.jpg)" as output
3. Click "Convert File"
4. Progress bar appears
5. Success message displays
6. Navigate to output file location
7. Open converted JPG file

**Pass Criteria:** 
- Conversion completes without errors
- Output file exists
- Output file opens correctly
- Image quality acceptable

**Repeat for:**
- PNG → JPG ✓
- JPG → PNG ✓
- PNG → BMP ✓
- PNG → GIF ✓
- PNG → TIFF ✓

#### Test: Text File Conversion
1. Select a .txt file
2. Choose any output format
3. Click "Convert File"

**Pass Criteria:** Conversion completes (may just copy file)

#### Test: Large File Handling
1. Select a large file (>100 MB)
2. Start conversion
3. Observe progress indicator
4. Wait for completion

**Pass Criteria:**
- Application remains responsive
- Progress indicator active
- Conversion completes or shows appropriate error

#### Test: Invalid File
1. Select a corrupted or invalid file
2. Try to convert
3. Observe error handling

**Pass Criteria:**
- Application doesn't crash
- User-friendly error message displayed
- Can continue using application

### Error Handling Tests

#### Test: No File Selected
1. Don't select any file
2. Try to click "Convert File" button

**Pass Criteria:** Button is disabled, cannot proceed

#### Test: Insufficient Permissions
1. Select a file in protected directory
2. Try to convert

**Pass Criteria:** Appropriate error message about permissions

#### Test: Insufficient Disk Space
1. Select file to convert to drive with no space
2. Try to convert

**Pass Criteria:** Error message about disk space

### UI Responsiveness Tests

#### Test: Window Resize
1. Try to resize window

**Pass Criteria:** Window doesn't resize (fixed dialog)

#### Test: Multiple Conversions
1. Convert a file
2. Immediately select another file
3. Convert again

**Pass Criteria:** Can perform multiple conversions in sequence

#### Test: Cancel During Conversion
1. Start converting large file
2. Try to close window during conversion

**Pass Criteria:** Application handles gracefully (waits or cancels cleanly)

## Installer Testing

### Build Installer Test

```powershell
# Build the installer
.\build.ps1
```

**Expected:**
- NuGet restore succeeds
- dotnet publish succeeds
- Inno Setup compiles successfully
- output\FileConverterSetup.exe created
- File size: 100-150 MB

### Installer Integrity Test

```powershell
# Verify installer file
Get-FileHash .\output\FileConverterSetup.exe -Algorithm SHA256
```

**Expected:** Hash value returned, no errors

### Installer Launch Test

1. Double-click FileConverterSetup.exe
2. Installer GUI opens

**Pass Criteria:** 
- Visual wizard appears
- No UAC errors
- Professional appearance

### Installation Wizard Test

#### Welcome Page
- Text clearly visible
- Next button works

#### License Page
- License text displays
- Must accept to proceed
- Next button enabled after accepting

#### Information Page
- README displays
- Next button works

#### Directory Selection
- Default: C:\Program Files\FileConverter
- Browse button works
- Can change directory
- Disk space shown

#### Start Menu Folder
- Default: FileConverter
- Can customize

#### Additional Tasks
- Desktop icon checkbox
- Quick Launch checkbox
- Can select/deselect

#### Ready to Install
- Summary of choices shown
- Install button visible

#### Installing
- Progress bar animates
- File copying messages
- Doesn't hang

#### Completion
- Completion message
- Launch option checkbox
- Finish button

**Pass Criteria:** All pages display correctly, wizard completes successfully

## Clean System Testing

### Test Environment Setup

Use a **clean Windows VM**:
- Windows 10 or 11 (64-bit)
- Fresh installation or reset
- **No .NET pre-installed** (very important!)
- No Visual Studio or development tools
- Standard user + admin account

### Test: Fresh Installation

1. **Verify Clean State**
```powershell
# Check .NET not installed
dotnet --version  # Should fail: command not found
```

2. **Copy Installer**
- Transfer FileConverterSetup.exe to VM
- Verify file size correct (~100-150 MB)

3. **Run Installer**
- Double-click installer
- Complete wizard (accept defaults)
- Select desktop icon option

4. **Verify Installation**

Check files installed:
```powershell
dir "C:\Program Files\FileConverter"
```

Expected: FileConverter.exe and many DLLs present

Check Start Menu:
```
Start Menu → FileConverter folder exists
Contains: FileConverter, Uninstall shortcuts
```

Check Desktop:
```
Desktop → FileConverter shortcut exists
```

5. **Launch Application**
- Click Start Menu shortcut
- Application launches

**Pass Criteria:** Application runs without any .NET installation errors

6. **Test Functionality**
- Convert an image (PNG to JPG)
- Verify output file

**Pass Criteria:** Conversion works, proving all dependencies bundled

7. **Check Uninstaller Registration**
```
Settings → Apps → Apps & features
Search for "FileConverter"
```

**Pass Criteria:** FileConverter appears in list with version number

### Test: Uninstallation

1. **Uninstall via Settings**
- Settings → Apps → FileConverter → Uninstall
- Uninstall wizard appears
- Complete uninstallation

2. **Verify Removal**

Check files removed:
```powershell
Test-Path "C:\Program Files\FileConverter"  # Should be False
```

Check shortcuts removed:
```
Start Menu → FileConverter folder gone
Desktop → FileConverter shortcut gone
```

Check registry cleaned:
```powershell
Get-ItemProperty "HKLM:\SOFTWARE\FileConverter" -ErrorAction SilentlyContinue
# Should return nothing
```

**Pass Criteria:** All files, shortcuts, and registry entries removed

### Test: Reinstallation

1. Run installer again
2. Install to same location
3. Verify works correctly

**Pass Criteria:** Clean reinstall works

### Test: Upgrade Installation

1. Install version 1.0.0
2. Install version 1.0.1 over it
3. Verify upgrade works

**Pass Criteria:** Old version removed, new version installed

## Performance Testing

### Startup Time Test
1. Launch application
2. Measure time to GUI appearance

**Expected:** < 3 seconds on modern hardware

### Small File Conversion
1. Convert 1 MB image
2. Measure time

**Expected:** < 5 seconds

### Large File Conversion
1. Convert 100 MB file
2. Monitor performance
3. Check CPU/memory usage

**Expected:**
- Completes without errors
- Memory usage reasonable (< 500 MB)
- Application remains responsive

## Compatibility Testing

### Windows Versions
Test on:
- ✅ Windows 10 (version 1607+)
- ✅ Windows 11
- ❌ Windows 7/8 (should fail gracefully)

### Windows Editions
- ✅ Home
- ✅ Pro
- ✅ Enterprise

### Architecture
- ✅ 64-bit (x64)
- ❌ 32-bit (should detect and show error)

## Security Testing

### Antivirus Scan
1. Upload FileConverterSetup.exe to VirusTotal
2. Check results

**Expected:** 0 or very few detections (false positives)

### Windows Defender SmartScreen
1. Download installer from internet
2. Run on clean system
3. Observe SmartScreen behavior

**Expected:** May warn about unknown publisher (normal for unsigned apps)

### Permissions Test
1. Install as admin
2. Run as standard user
3. Try file conversions

**Expected:** Works without requiring admin after installation

## Automated Testing Script

```powershell
# Automated test runner
param(
    [string]$TestPublishPath = "test-publish"
)

Write-Host "FileConverter Automated Tests" -ForegroundColor Cyan
Write-Host "=============================" -ForegroundColor Cyan
Write-Host ""

$passed = 0
$failed = 0

# Test 1: Build
Write-Host "Test 1: Build..." -NoNewline
try {
    dotnet build --configuration Release --nologo --verbosity quiet
    if ($LASTEXITCODE -eq 0) {
        Write-Host " PASS" -ForegroundColor Green
        $passed++
    } else {
        Write-Host " FAIL" -ForegroundColor Red
        $failed++
    }
} catch {
    Write-Host " FAIL" -ForegroundColor Red
    $failed++
}

# Test 2: Publish
Write-Host "Test 2: Publish..." -NoNewline
try {
    dotnet publish --configuration Release --runtime win-x64 --self-contained true --output $TestPublishPath --nologo --verbosity quiet
    if ($LASTEXITCODE -eq 0) {
        Write-Host " PASS" -ForegroundColor Green
        $passed++
    } else {
        Write-Host " FAIL" -ForegroundColor Red
        $failed++
    }
} catch {
    Write-Host " FAIL" -ForegroundColor Red
    $failed++
}

# Test 3: Check output files
Write-Host "Test 3: Output files..." -NoNewline
$exeExists = Test-Path "$TestPublishPath\FileConverter.exe"
$dllCount = (Get-ChildItem "$TestPublishPath\*.dll" -ErrorAction SilentlyContinue).Count
if ($exeExists -and $dllCount -gt 400) {
    Write-Host " PASS (EXE + $dllCount DLLs)" -ForegroundColor Green
    $passed++
} else {
    Write-Host " FAIL" -ForegroundColor Red
    $failed++
}

# Test 4: File size check
Write-Host "Test 4: File size..." -NoNewline
$totalSize = (Get-ChildItem $TestPublishPath -Recurse -File | Measure-Object -Property Length -Sum).Sum / 1MB
if ($totalSize -gt 100 -and $totalSize -lt 500) {
    Write-Host " PASS ($([math]::Round($totalSize, 1)) MB)" -ForegroundColor Green
    $passed++
} else {
    Write-Host " WARN (Unexpected size: $([math]::Round($totalSize, 1)) MB)" -ForegroundColor Yellow
    $passed++
}

# Summary
Write-Host ""
Write-Host "=============================" -ForegroundColor Cyan
Write-Host "Tests Passed: $passed" -ForegroundColor Green
Write-Host "Tests Failed: $failed" -ForegroundColor $(if ($failed -eq 0) { "Green" } else { "Red" })
Write-Host "=============================" -ForegroundColor Cyan

# Cleanup
Remove-Item $TestPublishPath -Recurse -Force -ErrorAction SilentlyContinue
```

## Test Checklist

Before Release:

- [ ] All build tests pass
- [ ] All functional tests pass
- [ ] Installer builds successfully
- [ ] Tested on clean Windows 10 VM
- [ ] Tested on clean Windows 11 VM
- [ ] All conversions work correctly
- [ ] No crashes or errors
- [ ] Uninstaller works correctly
- [ ] Reinstallation works
- [ ] Performance acceptable
- [ ] Antivirus scan clean
- [ ] Documentation accurate
- [ ] Version numbers updated

## Reporting Issues

When reporting test failures, include:

1. **Test Name:** Which test failed
2. **Environment:** OS version, architecture
3. **Steps:** Exact steps taken
4. **Expected:** What should happen
5. **Actual:** What actually happened
6. **Screenshots:** If applicable
7. **Logs:** Error messages, stack traces

## Continuous Testing

Regular testing schedule:

- **Daily:** Build tests during development
- **Weekly:** Full functional tests
- **Before Release:** Complete test suite + clean VM testing
- **After Release:** Monitor user bug reports

---

For more information, see:
- [CONTRIBUTING.md](CONTRIBUTING.md) - Contribution guidelines
- [README.md](README.md) - Project overview
- [INSTALLER_GUIDE.md](INSTALLER_GUIDE.md) - Installer details
