[Setup]
AppId={{8E38F630-4277-49C4-A329-AC18D68A5101}
AppName=SpotOverlay
AppVersion=1.0.0
AppVerName=SpotOverlay 1.0.0
AppPublisher=TudjixLab
DefaultDirName={localappdata}\SpotOverlay
DefaultGroupName=SpotOverlay
DisableDirPage=yes
DisableProgramGroupPage=yes
OutputDir=Installer
OutputBaseFilename=SpotOverlay-Setup
SetupIconFile=SpotOverlay.ico
UninstallDisplayIcon={app}\SpotOverlay.exe
Compression=lzma2/max
SolidCompression=yes
WizardStyle=modern
PrivilegesRequired=lowest
ArchitecturesAllowed=x64compatible
MinVersion=10.0.22000
CloseApplications=yes
RestartApplications=no
VersionInfoVersion=1.0.0.0
VersionInfoCompany=TudjixLab
VersionInfoDescription=SpotOverlay Installer
VersionInfoProductName=SpotOverlay
VersionInfoProductVersion=1.0.0

[Languages]
Name: "russian"; MessagesFile: "compiler:Languages\Russian.isl"
Name: "english"; MessagesFile: "compiler:Default.isl"

[Tasks]
Name: "desktopicon"; Description: "{cm:CreateDesktopIcon}"; GroupDescription: "{cm:AdditionalIcons}"
Name: "autostart"; Description: "Start SpotOverlay with Windows"; Languages: english
Name: "autostart"; Description: "Запускать SpotOverlay вместе с Windows"; Languages: russian

[Files]
Source: "publish\SpotOverlay.exe"; DestDir: "{app}"; Flags: ignoreversion
Source: "SpotOverlay.ico"; DestDir: "{app}"; Flags: ignoreversion

[Icons]
Name: "{group}\SpotOverlay"; Filename: "{app}\SpotOverlay.exe"; IconFilename: "{app}\SpotOverlay.ico"
Name: "{group}\Удалить SpotOverlay"; Filename: "{uninstallexe}"
Name: "{userdesktop}\SpotOverlay"; Filename: "{app}\SpotOverlay.exe"; IconFilename: "{app}\SpotOverlay.ico"; Tasks: desktopicon

[Registry]
Root: HKCU; Subkey: "Software\Microsoft\Windows\CurrentVersion\Run"; ValueType: string; ValueName: "SpotOverlay"; ValueData: """{app}\SpotOverlay.exe"""; Flags: uninsdeletevalue; Tasks: autostart

[Run]
Filename: "{app}\SpotOverlay.exe"; Description: "{cm:LaunchProgram,SpotOverlay}"; Flags: nowait postinstall skipifsilent

[UninstallRun]
Filename: "{sys}\taskkill.exe"; Parameters: "/F /IM SpotOverlay.exe"; Flags: runhidden waituntilterminated; RunOnceId: "StopSpotOverlay"

[UninstallDelete]
Type: files; Name: "{app}\settings.json"
Type: dirifempty; Name: "{app}"

[Code]
procedure CurStepChanged(CurStep: TSetupStep);
var
  Config: AnsiString;
  AutoStartValue: String;
  ResultCode: Integer;
begin
  if CurStep = ssInstall then
  begin
    Exec(
      ExpandConstant('{sys}\taskkill.exe'),
      '/F /IM SpotOverlay.exe',
      '',
      SW_HIDE,
      ewWaitUntilTerminated,
      ResultCode
    );
  end;

  if CurStep = ssPostInstall then
  begin
    if WizardIsTaskSelected('autostart') then
      AutoStartValue := 'true'
    else
    begin
      AutoStartValue := 'false';
      RegDeleteValue(
        HKCU,
        'Software\Microsoft\Windows\CurrentVersion\Run',
        'SpotOverlay'
      );
    end;

    Config :=
      '{' + #13#10 +
      '  "Left": null,' + #13#10 +
      '  "Top": null,' + #13#10 +
      '  "IdleOpacity": 0.10,' + #13#10 +
      '  "ActiveOpacity": 1.00,' + #13#10 +
      '  "AutoStart": ' + AutoStartValue + #13#10 +
      '}';

    SaveStringToFile(
      ExpandConstant('{app}\settings.json'),
      Config,
      False
    );
  end;
end;
