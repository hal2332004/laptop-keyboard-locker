param(
    [switch]$Uninstall
)

$ErrorActionPreference = "Stop"
$RootDir = Split-Path -Parent $MyInvocation.MyCommand.Path
$DriverDir = Join-Path $RootDir "interception-driver"
$ZipPath = Join-Path $DriverDir "Interception.zip"
$DownloadUrl = "https://github.com/oblitum/Interception/releases/download/v1.0.1/Interception.zip"

$isAdmin = ([Security.Principal.WindowsPrincipal] [Security.Principal.WindowsIdentity]::GetCurrent()).IsInRole([Security.Principal.WindowsBuiltInRole]::Administrator)
if (-not $isAdmin) {
    Write-Host "[LOI] Vui long chay script bang quyen Administrator." -ForegroundColor Red
    exit 1
}

if (-not (Test-Path $DriverDir)) {
    New-Item -ItemType Directory -Path $DriverDir | Out-Null
}

$installerExe = Get-ChildItem -Path $DriverDir -Filter "install-interception.exe" -Recurse -ErrorAction SilentlyContinue | Select-Object -First 1

if (-not $installerExe) {
    Write-Host "Dang tai Interception driver chinh thuc (v1.0.1) tu GitHub..." -ForegroundColor Cyan
    [Net.ServicePointManager]::SecurityProtocol = [Net.SecurityProtocolType]::Tls12
    Invoke-WebRequest -Uri $DownloadUrl -OutFile $ZipPath -UseBasicParsing

    Write-Host "Dang giai nen Interception.zip..." -ForegroundColor Cyan
    Expand-Archive -Path $ZipPath -DestinationPath $DriverDir -Force

    $installerExe = Get-ChildItem -Path $DriverDir -Filter "install-interception.exe" -Recurse -ErrorAction SilentlyContinue | Select-Object -First 1
}

if (-not $installerExe) {
    Write-Host "[LOI] Khong tim thay install-interception.exe sau khi giai nen." -ForegroundColor Red
    exit 1
}

if ($Uninstall) {
    Write-Host "Dang go bo Interception driver..." -ForegroundColor Yellow
    & $installerExe.FullName /uninstall
    if ($LASTEXITCODE -ne 0) {
        Write-Host "[LOI] Go driver that bai (ma loi: $LASTEXITCODE)." -ForegroundColor Red
        exit $LASTEXITCODE
    }
    Write-Host ""
    Write-Host "Da go Interception driver thanh cong. Hay khoi dong lai Windows 1 lan de hoan tat." -ForegroundColor Green
    exit 0
}

# Copy 64-bit interception.dll next to LaptopKeyboardLocker.exe
$dllFile = Get-ChildItem -Path $DriverDir -Filter "interception.dll" -Recurse -ErrorAction SilentlyContinue |
    Where-Object { $_.DirectoryName -match "\\x64$" } |
    Select-Object -First 1

if (-not $dllFile) {
    Write-Host "[LOI] Khong tim thay file x64 interception.dll." -ForegroundColor Red
    exit 1
}

Copy-Item -Path $dllFile.FullName -Destination (Join-Path $RootDir "interception.dll") -Force
Write-Host "Da chep interception.dll (x64) vao thu muc ung dung." -ForegroundColor Green

Write-Host "Dang cai dat Interception driver..." -ForegroundColor Cyan
& $installerExe.FullName /install
if ($LASTEXITCODE -ne 0) {
    Write-Host "[LOI] Cai dat driver that bai (ma loi: $LASTEXITCODE)." -ForegroundColor Red
    exit $LASTEXITCODE
}

Write-Host ""
Write-Host "=================================================================" -ForegroundColor Green
Write-Host " CAI DAT DRIVER THANH CONG!" -ForegroundColor Green
Write-Host " Vui long KHOI DONG LAI (Restart) Windows 1 LAN DUY NHAT." -ForegroundColor Yellow
Write-Host " Sau khi khoi dong lai, chay LaptopKeyboardLocker.exe:" -ForegroundColor White
Write-Host " - Khong bao gio can restart lai khi bat/tat ban phim laptop." -ForegroundColor White
Write-Host " - Phim tat bat/tat nhanh: Ctrl + Alt + F12 (hoac click dup icon)." -ForegroundColor White
Write-Host "=================================================================" -ForegroundColor Green
