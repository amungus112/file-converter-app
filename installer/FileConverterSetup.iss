#ifndef APP_VERSION
  #define APP_VERSION "1.0.0"
#endif

#ifndef PUBLISH_DIR
  #define PUBLISH_DIR "..\\artifacts\\publish\\win-x64"
#endif

#ifndef OUTPUT_DIR
  #define OUTPUT_DIR "..\\artifacts"
#endif

#define AppName "FileConverter"
#define AppPublisher "FileConverter"
#define AppExeName "FileConverter.exe"

[Setup]
AppId={{C0FE82D1-5CB4-4C3A-9E04-6BC93EF6A8CF}}
AppName={#AppName}
AppVersion={#APP_VERSION}
AppVerName={#AppName} {#APP_VERSION}
AppPublisher={#AppPublisher}
DefaultDirName={autopf}\{#AppName}
DefaultGroupName={#AppName}
LicenseFile={#SourcePath}\license.rtf
DisableProgramGroupPage=no
DisableWelcomePage=no
DisableReadyPage=no
DisableFinishedPage=no
WizardStyle=modern
OutputDir={#OUTPUT_DIR}
OutputBaseFilename=FileConverterSetup
Compression=lzma2
SolidCompression=yes
ArchitecturesInstallIn64BitMode=x64
PrivilegesRequired=admin
UninstallDisplayIcon={app}\{#AppExeName}
RestartIfNeededByRun=False
CloseApplications=force
SetupLogging=yes
VersionInfoVersion={#APP_VERSION}

[Languages]
Name: "english"; MessagesFile: "compiler:Default.isl"

[Tasks]
Name: "desktopicon"; Description: "{cm:CreateDesktopIcon}"; GroupDescription: "{cm:AdditionalIcons}"; Flags: unchecked

[Files]
Source: "{#PUBLISH_DIR}\\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs

[Dirs]
Name: "{app}"; Permissions: users-modify

[Icons]
Name: "{autoprograms}\{#AppName}"; Filename: "{app}\{#AppExeName}"
Name: "{autoprograms}\{#AppName}\Uninstall {#AppName}"; Filename: "{uninstallexe}"
Name: "{autodesktop}\{#AppName}"; Filename: "{app}\{#AppExeName}"; Tasks: desktopicon

[Run]
Filename: "{app}\\VC_redist.x64.exe"; Parameters: "/install /passive /norestart"; StatusMsg: "Installing Microsoft Visual C++ Redistributable..."; Flags: runhidden shellexec waituntilterminated; Check: ShouldInstallVCRedist
Filename: "{app}\{#AppExeName}"; Description: "{cm:LaunchProgram,{#AppName}}"; Flags: nowait postinstall skipifsilent

[UninstallRun]
Filename: "{log}"; Flags: skipifdoesntexist

[Code]
function IsVCRedistInstalled(): Boolean;
var
  Success: Boolean;
  RegVersion: Cardinal;
begin
  Result := False;
  if RegQueryDWordValue(HKEY_LOCAL_MACHINE, 'SOFTWARE\\Microsoft\\VisualStudio\\14.0\\VC\\Runtimes\\x64', 'Installed', RegVersion) then
  begin
    Result := RegVersion = 1;
    if Result then Exit;
  end;

  if RegQueryDWordValue(HKEY_LOCAL_MACHINE, 'SOFTWARE\\Wow6432Node\\Microsoft\\VisualStudio\\14.0\\VC\\Runtimes\\x64', 'Installed', RegVersion) then
  begin
    Result := RegVersion = 1;
  end;
end;

function ShouldInstallVCRedist(): Boolean;
begin
  Result := (not IsVCRedistInstalled()) and FileExists(ExpandConstant('{app}\\VC_redist.x64.exe'));
end;
