; SmartPlan AI kurulum betiği (Inno Setup 6)
; Derlemeden önce uygulamayı yayınlayın:
;   dotnet publish SmartPlan.UI -c Release -r win-x64 --self-contained true -o Kurulum\yayin
; Sonra bu dosyayı Inno Setup ile derleyin:
;   ISCC.exe Kurulum\SmartPlanAI.iss
; Kurulum dosyası Kurulum\cikti\SmartPlanAI_Kurulum.exe olarak oluşur.

#define UygulamaAdi "SmartPlan AI"
#define UygulamaSurumu "1.0.0"
#define UygulamaExe "SmartPlan.UI.exe"

[Setup]
AppId={{6F1C2B7A-4E2D-4C55-9B1E-3D8A0F5C7E21}
AppName={#UygulamaAdi}
AppVersion={#UygulamaSurumu}
AppPublisher=Aybüke TÜRK
DefaultDirName={autopf}\{#UygulamaAdi}
DefaultGroupName={#UygulamaAdi}
DisableProgramGroupPage=yes
OutputDir=cikti
OutputBaseFilename=SmartPlanAI_Kurulum
SetupIconFile=..\SmartPlan.UI\SmartPlan.ico
UninstallDisplayIcon={app}\{#UygulamaExe}
Compression=lzma2/max
SolidCompression=yes
WizardStyle=modern
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
PrivilegesRequiredOverridesAllowed=dialog

[Languages]
Name: "turkish"; MessagesFile: "compiler:Languages\Turkish.isl"

[Tasks]
Name: "masaustu"; Description: "Masaüstüne kısayol oluştur"; GroupDescription: "Ek simgeler:"

[Files]
Source: "yayin\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs

[Icons]
Name: "{group}\{#UygulamaAdi}"; Filename: "{app}\{#UygulamaExe}"
Name: "{group}\{#UygulamaAdi} Kaldır"; Filename: "{uninstallexe}"
Name: "{autodesktop}\{#UygulamaAdi}"; Filename: "{app}\{#UygulamaExe}"; Tasks: masaustu

[Run]
Filename: "{app}\{#UygulamaExe}"; Description: "{#UygulamaAdi} uygulamasını başlat"; Flags: nowait postinstall skipifsilent
