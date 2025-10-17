; Inno Setup Script for FileConverter
; This creates a traditional Windows GUI installer with visual wizard

#define MyAppName "FileConverter"
#define MyAppVersion "1.0.0"
#define MyAppPublisher "FileConverter"
#define MyAppURL "https://fileconverter.example.com"
#define MyAppExeName "FileConverter.exe"

[Setup]
; Application information
AppId={{B8E9C5F0-4A3D-4F2E-9A1B-3C7D8E9F0A1B}
AppName={#MyAppName}
AppVersion={#MyAppVersion}
AppPublisher={#MyAppPublisher}
AppPublisherURL={#MyAppURL}
AppSupportURL={#MyAppURL}
AppUpdatesURL={#MyAppURL}
AppCopyright=Copyright © 2025 {#MyAppPublisher}

; Installation directories
DefaultDirName={autopf}\{#MyAppName}
DefaultGroupName={#MyAppName}
DisableProgramGroupPage=no

; Output settings
OutputDir=..\output
OutputBaseFilename=FileConverterSetup
SetupIconFile=resources\setup-icon.ico
UninstallDisplayIcon={app}\{#MyAppExeName}

; Compression
Compression=lzma2/max
SolidCompression=yes

; Visual wizard settings - creates traditional Windows installer GUI
WizardStyle=modern
WizardImageFile=resources\wizard-large.bmp
WizardSmallImageFile=resources\wizard-small.bmp

; Windows version requirements
MinVersion=10.0
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible

; Privileges
PrivilegesRequired=admin
PrivilegesRequiredOverridesAllowed=dialog

; License and documentation
LicenseFile=resources\LICENSE.txt
InfoBeforeFile=resources\README.txt

; Uninstaller
UninstallDisplayName={#MyAppName}
CreateUninstallRegKey=yes
UninstallFilesDir={app}\uninstall

[Languages]
Name: "english"; MessagesFile: "compiler:Default.isl"

[Tasks]
Name: "desktopicon"; Description: "{cm:CreateDesktopIcon}"; GroupDescription: "{cm:AdditionalIcons}"; Flags: unchecked
Name: "quicklaunchicon"; Description: "Create a &Quick Launch icon"; GroupDescription: "{cm:AdditionalIcons}"; Flags: unchecked

[Files]
; Main application files - all self-contained .NET runtime and dependencies
Source: "..\publish\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs

; FFmpeg binaries
Source: "..\publish\libs\ffmpeg\*"; DestDir: "{app}\libs\ffmpeg"; Flags: ignoreversion recursesubdirs createallsubdirs

; Runtime files
Source: "..\publish\*.dll"; DestDir: "{app}"; Flags: ignoreversion
Source: "..\publish\*.exe"; DestDir: "{app}"; Flags: ignoreversion
Source: "..\publish\*.json"; DestDir: "{app}"; Flags: ignoreversion

[Icons]
; Start menu shortcuts
Name: "{group}\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"; IconFilename: "{app}\{#MyAppExeName}"
Name: "{group}\Uninstall {#MyAppName}"; Filename: "{uninstallexe}"

; Desktop shortcut (if selected)
Name: "{autodesktop}\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"; Tasks: desktopicon

; Quick Launch shortcut (if selected)
Name: "{userappdata}\Microsoft\Internet Explorer\Quick Launch\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"; Tasks: quicklaunchicon

[Registry]
; Register application for Windows
Root: HKLM; Subkey: "Software\{#MyAppPublisher}\{#MyAppName}"; ValueType: string; ValueName: "InstallPath"; ValueData: "{app}"; Flags: uninsdeletekey
Root: HKLM; Subkey: "Software\{#MyAppPublisher}\{#MyAppName}"; ValueType: string; ValueName: "Version"; ValueData: "{#MyAppVersion}"; Flags: uninsdeletekey

[Run]
; Option to launch application after installation
Filename: "{app}\{#MyAppExeName}"; Description: "{cm:LaunchProgram,{#StringChange(MyAppName, '&', '&&')}}"; Flags: nowait postinstall skipifsilent

[Code]
var
  ProgressPage: TOutputProgressWizardPage;

procedure InitializeWizard;
begin
  // Create custom progress page
  ProgressPage := CreateOutputProgressPage('Installing', 'Please wait while Setup installs ' + ExpandConstant('{#MyAppName}') + ' on your computer.');
end;

procedure CurStepChanged(CurStep: TSetupStep);
begin
  if CurStep = ssInstall then
  begin
    ProgressPage.SetText('Copying files...', '');
    ProgressPage.SetProgress(0, 100);
    ProgressPage.Show;
  end;
  
  if CurStep = ssPostInstall then
  begin
    ProgressPage.SetText('Finalizing installation...', '');
    ProgressPage.SetProgress(100, 100);
  end;
end;

procedure DeinitializeSetup();
begin
  if ProgressPage <> nil then
    ProgressPage.Hide;
end;

function InitializeSetup(): Boolean;
begin
  Result := True;
  MsgBox('Welcome to ' + ExpandConstant('{#MyAppName}') + ' Setup!' + #13#10#13#10 +
         'This installer will guide you through the installation process.' + #13#10#13#10 +
         'Click Next to continue.', mbInformation, MB_OK);
end;

procedure CurPageChanged(CurPageID: Integer);
begin
  if CurPageID = wpSelectDir then
  begin
    WizardForm.DirEdit.Text := ExpandConstant('{autopf}\{#MyAppName}');
  end;
end;
