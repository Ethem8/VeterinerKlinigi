Unicode true
SetCompressor /SOLID lzma
!include "MUI2.nsh"
!include "x64.nsh"
!define AD "Veteriner Kliniği Yönetim Sistemi"
!define SURUM "1.0.0"
!define ANAHTAR "Software\Microsoft\Windows\CurrentVersion\Uninstall\VeterinerKlinigi"
Name "${AD}"
OutFile "VeterinerKlinigi_Kurulum.exe"
InstallDir "$LOCALAPPDATA\Programs\VeterinerKlinigi"
RequestExecutionLevel user
ManifestDPIAware true
BrandingText "YMH219 Dönem Projesi - İbrahim Ethem Erkan"
VIProductVersion "1.0.0.0"
VIAddVersionKey "ProductName" "${AD}"
VIAddVersionKey "FileDescription" "${AD} Kurulumu"
VIAddVersionKey "FileVersion" "${SURUM}"
VIAddVersionKey "LegalCopyright" "İbrahim Ethem Erkan"
!define MUI_ICON "klinik.ico"
!define MUI_UNICON "klinik.ico"
!define MUI_WELCOMEFINISHPAGE_BITMAP "yan.bmp"
!define MUI_ABORTWARNING
!insertmacro MUI_PAGE_WELCOME
!insertmacro MUI_PAGE_DIRECTORY
!insertmacro MUI_PAGE_INSTFILES
!define MUI_FINISHPAGE_RUN "$INSTDIR\VeterinerKlinigi.exe"
!insertmacro MUI_PAGE_FINISH
!insertmacro MUI_UNPAGE_CONFIRM
!insertmacro MUI_UNPAGE_INSTFILES
!insertmacro MUI_LANGUAGE "Turkish"

Function .onInit
  ${IfNot} ${RunningX64}
    MessageBox MB_ICONSTOP "Bu uygulama 64 bit Windows gerektirir."
    Abort
  ${EndIf}
  ${IfNot} ${FileExists} "$PROGRAMFILES64\dotnet\shared\Microsoft.WindowsDesktop.App\10.*"
    MessageBox MB_YESNO|MB_ICONEXCLAMATION "Bu bilgisayarda .NET 10 Masaüstü Çalışma Zamanı (x64) bulunamadı. Uygulama onsuz açılmaz.$\r$\n$\r$\nMicrosoft indirme sayfası açılsın mı? (Listeden $\".NET Desktop Runtime - x64$\" seçin.)" /SD IDNO IDNO devam
    ExecShell "open" "https://dotnet.microsoft.com/download/dotnet/10.0"
    devam:
  ${EndIf}
FunctionEnd

Section "Uygulama"
  SetOutPath "$INSTDIR"
  File /r "app\*"
  File "klinik.ico"
  WriteUninstaller "$INSTDIR\Kaldir.exe"
  CreateShortCut "$SMPROGRAMS\Veteriner Kliniği.lnk" "$INSTDIR\VeterinerKlinigi.exe" "" "$INSTDIR\klinik.ico"
  CreateShortCut "$DESKTOP\Veteriner Kliniği.lnk" "$INSTDIR\VeterinerKlinigi.exe" "" "$INSTDIR\klinik.ico"
  WriteRegStr HKCU "${ANAHTAR}" "DisplayName" "${AD}"
  WriteRegStr HKCU "${ANAHTAR}" "DisplayVersion" "${SURUM}"
  WriteRegStr HKCU "${ANAHTAR}" "Publisher" "İbrahim Ethem Erkan"
  WriteRegStr HKCU "${ANAHTAR}" "DisplayIcon" "$INSTDIR\klinik.ico"
  WriteRegStr HKCU "${ANAHTAR}" "UninstallString" '"$INSTDIR\Kaldir.exe"'
  WriteRegDWORD HKCU "${ANAHTAR}" "NoModify" 1
  WriteRegDWORD HKCU "${ANAHTAR}" "NoRepair" 1
SectionEnd

; Yalnızca kurulan dosyalar silinir; hasta kayıtları (%LocalAppData%\VeterinerKlinigi) korunur.
Section "Uninstall"
  Delete "$INSTDIR\*.dll"
  Delete "$INSTDIR\VeterinerKlinigi.exe"
  Delete "$INSTDIR\VeterinerKlinigi.runtimeconfig.json"
  Delete "$INSTDIR\klinik.ico"
  Delete "$INSTDIR\Kaldir.exe"
  RMDir "$INSTDIR"
  Delete "$SMPROGRAMS\Veteriner Kliniği.lnk"
  Delete "$DESKTOP\Veteriner Kliniği.lnk"
  DeleteRegKey HKCU "${ANAHTAR}"
SectionEnd
