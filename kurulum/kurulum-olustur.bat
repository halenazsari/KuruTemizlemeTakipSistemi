@echo off
rem Kurulum dosyasını (setup .exe) oluşturur. Gerekenler: .NET 10 SDK ve Inno Setup 6.
cd /d "%~dp0.."

echo [1/2] Program yayinlaniyor (.NET kurulu olmayan bilgisayarlarda da calisacak sekilde)...
dotnet publish src\KuruTemizleme.UI -c Release -r win-x64 --self-contained true -o publish
if errorlevel 1 goto hata

echo [2/2] Kurulum dosyasi olusturuluyor...
set ISCC="%ProgramFiles(x86)%\Inno Setup 6\ISCC.exe"
if not exist %ISCC% set ISCC="%LocalAppData%\Programs\Inno Setup 6\ISCC.exe"
if not exist %ISCC% (
  echo Inno Setup 6 bulunamadi. https://jrsoftware.org/isdl.php adresinden kurun.
  goto hata
)
%ISCC% kurulum\KuruTemizleme.iss
if errorlevel 1 goto hata

echo.
echo Tamam: kurulum dosyasi "cikti" klasorunde.
explorer cikti
pause
exit /b 0

:hata
echo.
echo Hata olustu, yukaridaki mesaji okuyun.
pause
exit /b 1
