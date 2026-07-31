#define MyAppName "DesktopDate"
#define MyAppVersion "1.0.0"
#define MyAppPublisher "[TODO — confirm publisher name]"
#define MyAppExeName "DesktopDate.exe"
#define MyAppId "{{7E7E65F0-3B7E-4D43-9E67-C0B55261E4A9}"
#define MyPublishDir "..\artifacts\publish\win-x64"

[Setup]
AppId={#MyAppId}
AppName={#MyAppName}
AppVersion={#MyAppVersion}
AppPublisher={#MyAppPublisher}
DefaultDirName={localappdata}\Programs\DesktopDate
DefaultGroupName=DesktopDate
DisableProgramGroupPage=yes
PrivilegesRequired=lowest
OutputDir=..\artifacts\installer
OutputBaseFilename=DesktopDate-Setup-x64
Compression=lzma
SolidCompression=yes
WizardStyle=modern
UninstallDisplayIcon={app}\{#MyAppExeName}
ArchitecturesInstallIn64BitMode=x64compatible
SetupIconFile=..\src\DesktopDate\Resources\DesktopDate.ico

[Languages]
Name: "english"; MessagesFile: "compiler:Default.isl"

[Tasks]
Name: "startwithwindows"; Description: "Launch DesktopDate when Windows starts"; Flags: checkedonce
Name: "desktopicon"; Description: "Create a desktop shortcut"; Flags: unchecked

[Files]
Source: "{#MyPublishDir}\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs

[Icons]
Name: "{group}\DesktopDate"; Filename: "{app}\{#MyAppExeName}"
Name: "{autodesktop}\DesktopDate"; Filename: "{app}\{#MyAppExeName}"; Tasks: desktopicon

[Run]
Filename: "{app}\{#MyAppExeName}"; Description: "Launch DesktopDate now"; Flags: nowait postinstall skipifsilent

[Registry]
Root: HKCU; Subkey: "Software\Microsoft\Windows\CurrentVersion\Run"; ValueType: string; ValueName: "DesktopDate"; ValueData: """{app}\{#MyAppExeName}"" --autostart"; Tasks: startwithwindows; Flags: uninsdeletevalue

[Code]
var
  RemoveSettingsCheckbox: TNewCheckBox;

procedure InitializeWizard;
begin
  RemoveSettingsCheckbox := TNewCheckBox.Create(WizardForm);
  RemoveSettingsCheckbox.Parent := WizardForm.FinishedPage;
  RemoveSettingsCheckbox.Caption := 'Remove local DesktopDate settings during uninstall';
  RemoveSettingsCheckbox.Top := WizardForm.FinishedLabel.Top + ScaleY(72);
  RemoveSettingsCheckbox.Left := WizardForm.FinishedLabel.Left;
  RemoveSettingsCheckbox.Width := WizardForm.FinishedLabel.Width;
  RemoveSettingsCheckbox.Visible := False;
end;

procedure CurUninstallStepChanged(CurUninstallStep: TUninstallStep);
var
  SettingsDir: string;
begin
  if CurUninstallStep = usPostUninstall then
  begin
    SettingsDir := ExpandConstant('{localappdata}\DesktopDate');
    if MsgBox('Do you want to remove local DesktopDate settings and logs?', mbConfirmation, MB_YESNO) = IDYES then
    begin
      DelTree(SettingsDir, True, True, True);
    end;
  end;
end;
