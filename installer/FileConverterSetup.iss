; Inno Setup script to package the FileConverter desktop application.
; Build the .NET publish output and download FFmpeg prior to invoking ISCC.exe.

#define ProjectRoot ".."
#define PublishDir ProjectRoot + "\\publish"
#define DistDir ProjectRoot + "\\dist"
#define AssetsDir ProjectRoot + "\\Assets"

#ifndef MyAppVersion
  #define MyAppVersion "1.0.0"
#endif

#define MyAppName "FileConverter"
#define MyAppPublisher "FileConverter"
#define MyAppExeName "FileConverter.App.exe"

[Setup]
AppId={{E544E4F4-6BB3-4F5D-A123-76BD74A4819B}}
AppName={#MyAppName}
AppVersion={#MyAppVersion}
AppPublisher={#MyAppPublisher}
AppPublisherURL=https://fileconverter.app
AppSupportURL=https://fileconverter.app/support
AppUpdatesURL=https://fileconverter.app/download
DefaultDirName={autopf}\\FileConverter
DefaultGroupName=FileConverter
AllowNoIcons=no
LicenseFile={#ProjectRoot}\\LICENSE.rtf
OutputDir={#DistDir}
OutputBaseFilename=FileConverterSetup
SetupIconFile={#AssetsDir}\\FileConverter.ico
UninstallDisplayIcon={app}\\{#MyAppExeName}
Compression=lzma
SolidCompression=yes
PrivilegesRequired=admin
PrivilegesRequiredOverridesAllowed=dialog
ArchitecturesAllowed=x64
ArchitecturesInstallIn64BitMode=x64
DisableProgramGroupPage=yes
DisableDirPage=no
WizardStyle=modern
VersionInfoVersion={#MyAppVersion}
VersionInfoCompany={#MyAppPublisher}
VersionInfoDescription=FileConverter desktop application with FFmpeg support
DefaultTasks=desktopicon
CloseApplications=no

[Languages]
Name: "english"; MessagesFile: "compiler:Default.isl"

[Tasks]
Name: "desktopicon"; Description: "{cm:CreateDesktopIcon}"; GroupDescription: "{cm:AdditionalIcons}"; Flags: checkedonce

[Files]
Source: "{#PublishDir}\\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs

[Icons]
Name: "{autoprograms}\\FileConverter"; Filename: "{app}\\{#MyAppExeName}"; IconFilename: "{app}\\{#MyAppExeName}"
Name: "{autodesktop}\\FileConverter"; Filename: "{app}\\{#MyAppExeName}"; IconFilename: "{app}\\{#MyAppExeName}"; Tasks: desktopicon

[Run]
Filename: "{app}\\{#MyAppExeName}"; Description: "{cm:LaunchProgram,{#MyAppName}}"; Flags: nowait postinstall skipifsilent

[UninstallDelete]
Type: filesandordirs; Name: "{app}\\logs"
