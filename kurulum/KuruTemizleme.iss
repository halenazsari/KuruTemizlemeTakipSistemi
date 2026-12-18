; Kuru Temizleme Takip Sistemi - Inno Setup kurulum betiği
; Derlemek için: kurulum\kurulum-olustur.bat dosyasını çift tıklayın (önce dotnet publish yapar, sonra bu betiği derler).

#define UygulamaAdi "Kuru Temizleme Takip Sistemi"
#define UygulamaSurumu "1.0.0"
#define ExeAdi "KuruTemizleme.exe"

[Setup]
AppId={{8E4C1F52-6B3A-4C7E-9F1D-2A5B7C9E0D13}
AppName={#UygulamaAdi}
AppVersion={#UygulamaSurumu}
AppPublisher=Halenaz Sarı
; Kullanıcı klasörüne kurulur: yönetici izni gerekmez ve program veritabanı dosyasını yanına yazabilir
; (Program Files'a kurulsaydı Veri\kurutemizleme.db dosyası oluşturulamazdı).
PrivilegesRequired=lowest
DefaultDirName={localappdata}\Programs\KuruTemizleme
DefaultGroupName={#UygulamaAdi}
DisableProgramGroupPage=yes
OutputDir=..\cikti
OutputBaseFilename=KuruTemizleme_Kurulum_{#UygulamaSurumu}
Compression=lzma2/max
SolidCompression=yes
WizardStyle=modern
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
UninstallDisplayIcon={app}\{#ExeAdi}

[Languages]
Name: "turkish"; MessagesFile: "compiler:Languages\Turkish.isl"

[Tasks]
Name: "masaustu"; Description: "{cm:CreateDesktopIcon}"; GroupDescription: "{cm:AdditionalIcons}"

[Files]
Source: "..\publish\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs

[Icons]
Name: "{group}\{#UygulamaAdi}"; Filename: "{app}\{#ExeAdi}"
Name: "{group}\{cm:UninstallProgram,{#UygulamaAdi}}"; Filename: "{uninstallexe}"
Name: "{autodesktop}\{#UygulamaAdi}"; Filename: "{app}\{#ExeAdi}"; Tasks: masaustu

[Run]
Filename: "{app}\{#ExeAdi}"; Description: "{cm:LaunchProgram,{#UygulamaAdi}}"; Flags: nowait postinstall skipifsilent
