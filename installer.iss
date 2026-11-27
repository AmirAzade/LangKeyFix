#ifndef AppVersion
  #define AppVersion "1.0.0"
#endif

#ifndef PublishDir
  #define PublishDir "publish"
#endif

[Setup]
AppId={{8F6E2C1A-5B34-4D89-9E2A-7C4A1D9E3F10}
AppName=LangKeyFix
AppVersion={#AppVersion}
AppPublisher=AmirAzade
AppPublisherURL=https://github.com/AmirAzade/LangKeyFix
AppSupportURL=https://github.com/AmirAzade/LangKeyFix/issues
DefaultDirName={autopf}\LangKeyFix
DefaultGroupName=LangKeyFix
PrivilegesRequired=lowest
PrivilegesRequiredOverridesAllowed=dialog
OutputDir=Output
OutputBaseFilename=LangKeyFix-Setup-{#AppVersion}
SetupIconFile=Assets\app.ico
UninstallDisplayIcon={app}\LangKeyFix.exe
Compression=lzma2/ultra64
SolidCompression=yes
WizardStyle=modern
CloseApplications=force
RestartApplications=no

[Languages]
Name: "english"; MessagesFile: "compiler:Default.isl"

[Tasks]
Name: "desktopicon"; Description: "{cm:CreateDesktopIcon}"; GroupDescription: "{cm:AdditionalIcons}"; Flags: unchecked

[Files]
Source: "{#PublishDir}\LangKeyFix.exe"; DestDir: "{app}"; Flags: ignoreversion

[Icons]
Name: "{group}\LangKeyFix"; Filename: "{app}\LangKeyFix.exe"
Name: "{group}\{cm:UninstallProgram,LangKeyFix}"; Filename: "{uninstallexe}"
Name: "{autodesktop}\LangKeyFix"; Filename: "{app}\LangKeyFix.exe"; Tasks: desktopicon

[Run]
Filename: "{app}\LangKeyFix.exe"; Parameters: "--show"; Description: "{cm:LaunchProgram,LangKeyFix}"; Flags: nowait postinstall skipifsilent
