[Setup]
AppId={{7A8A38C7-7E88-4A09-9AB8-7FF49AC3A83B}
AppName=VidFlow
AppVersion={#AppVersion}
AppPublisher=AchooLuv
AppPublisherURL=https://github.com/AchooLuv/DeskFlow
AppSupportURL=https://github.com/AchooLuv/DeskFlow/issues
AppUpdatesURL=https://github.com/AchooLuv/DeskFlow/releases
VersionInfoVersion={#AppVersion}
VersionInfoDescription=VidFlow Setup
VersionInfoProductName=VidFlow
DefaultDirName={localappdata}\Programs\VidFlow
DefaultGroupName=VidFlow
DisableProgramGroupPage=yes
PrivilegesRequired=lowest
MinVersion=10.0.17763
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
AppMutex=Local\VidFlow.SingleInstance
CloseApplications=no
SetupIconFile=..\assets\app.ico
UninstallDisplayIcon={app}\VidFlow.exe
OutputDir=..\build\release
OutputBaseFilename=VidFlow-v{#AppVersion}-Setup
Compression=lzma2/max
SolidCompression=yes

[Languages]
Name: "chinesesimp"; MessagesFile: "compiler:Languages\ChineseSimplified.isl"
Name: "english"; MessagesFile: "compiler:Default.isl"

[Files]
Source: "..\build\VidFlow-installed.exe"; DestDir: "{app}"; DestName: "VidFlow.exe"; Flags: ignoreversion
Source: "..\build\runtime-stage-slim\*"; DestDir: "{app}\runtime"; Flags: ignoreversion recursesubdirs
Source: "..\LICENSE"; DestDir: "{app}"
Source: "..\THIRD-PARTY-NOTICES.txt"; DestDir: "{app}"

[Tasks]
Name: "desktopicon"; Description: "{cm:CreateDesktopIcon}"; Flags: unchecked

[Icons]
Name: "{userprograms}\VidFlow"; Filename: "{app}\VidFlow.exe"; WorkingDir: "{app}"
Name: "{userdesktop}\VidFlow"; Filename: "{app}\VidFlow.exe"; WorkingDir: "{app}"; Tasks: desktopicon

[Registry]
Root: HKCU; Subkey: "Software\Microsoft\Windows\CurrentVersion\Run"; ValueName: "VidFlow"; Flags: uninsdeletevalue

[Run]
Filename: "{app}\VidFlow.exe"; Description: "{cm:LaunchProgram,VidFlow}"; Flags: nowait postinstall skipifsilent

[Code]
function InitializeSetup: Boolean;
begin
  Result := IsDotNetInstalled(net48, 0);
  if not Result then
    MsgBox(CustomMessage('DotNetRequired'), mbError, MB_OK);
end;

[CustomMessages]
chinesesimp.DotNetRequired=安装 VidFlow 前，请先安装 .NET Framework 4.8 或更高版本。
english.DotNetRequired=Install .NET Framework 4.8 or later before installing VidFlow.
