# Mở web trên localhost với CSDL test, chạy test, tự xuất Excel rồi tắt web.
# Chạy:  powershell -NoProfile -ExecutionPolicy Bypass -File tools\ChayTestLocalhost.ps1 -Web "D:\...\FPolyCinema.Web"
# Chỉ chạy các ca đọc bảng Account: thêm  -Loc "Category=CSDL"
param(
    [Parameter(Mandatory = $true)][string]$Web,             # thư mục chứa FPolyCinema.Web.csproj
    [ValidatePattern('^[A-Za-z0-9_]*Test[A-Za-z0-9_]*$')]   # tên CSDL phải có chữ Test
    [string]$Database = 'FPolyCinema_SeleniumTest',
    [string]$Loc = '',
    [int]$Cong = 5199
)
$ErrorActionPreference = 'Stop'
$goc = Split-Path $PSScriptRoot -Parent
$Web = (Resolve-Path -LiteralPath $Web).Path
$csproj = Join-Path $Web 'FPolyCinema.Web.csproj'
if (-not (Test-Path -LiteralPath $csproj)) { throw "Không thấy $csproj" }
if (Get-NetTCPConnection -LocalPort $Cong -State Listen -ErrorAction SilentlyContinue) {
    throw "Cổng $Cong đang được dùng. Hãy tắt chương trình đó hoặc chọn cổng khác bằng -Cong."
}

$url = "http://localhost:$Cong/"
$ketNoi = "Server=localhost;Database=$Database;Integrated Security=True;TrustServerCertificate=True;Connect Timeout=5"
# Các biến này chỉ có hiệu lực trong lần chạy này, chạy xong sẽ trả lại như cũ
$bien = [ordered]@{
    ASPNETCORE_ENVIRONMENT     = 'Development'
    ASPNETCORE_URLS            = "http://localhost:$Cong"
    ConnectionStrings__Default = "$ketNoi;MultipleActiveResultSets=False"
    TEST_BaseUrl               = $url
    TEST_AccountDb             = $ketNoi
    TEST_LoginEmail            = $null
    TEST_LoginPassword         = $null
}
$cu = @{}
foreach ($k in $bien.Keys) { $cu[$k] = [Environment]::GetEnvironmentVariable($k) }
$p = $null
$ma = 1
try {
    Write-Host '1/3. Build web...'
    & dotnet build $csproj -v q --nologo
    if ($LASTEXITCODE -ne 0) { throw 'Build web bị lỗi.' }

    foreach ($k in $bien.Keys) { [Environment]::SetEnvironmentVariable($k, $bien[$k]) }
    $logDir = Join-Path $goc 'TestResults'
    [void][IO.Directory]::CreateDirectory($logDir)
    $log = Join-Path $logDir 'web-localhost.log'
    Write-Host "2/3. Mở web tại $url với CSDL $Database..."
    $dll = Join-Path $Web 'bin\Debug\net8.0\FPolyCinema.Web.dll'
    $p = Start-Process dotnet -ArgumentList "`"$dll`"" -WorkingDirectory $Web -WindowStyle Hidden -PassThru `
        -RedirectStandardOutput $log -RedirectStandardError "$log.loi"
    $han = (Get-Date).AddSeconds(120)
    $sanSang = $false
    while (-not $sanSang -and (Get-Date) -lt $han) {
        if ($p.HasExited) { throw "Web không chạy được. Xem $log" }
        try { $sanSang = (Invoke-WebRequest -Uri $url -UseBasicParsing -TimeoutSec 5).StatusCode -eq 200 }
        catch { Start-Sleep -Seconds 1 }
    }
    if (-not $sanSang) { throw "Chờ 120 giây mà web chưa chạy. Xem $log" }

    Write-Host '3/3. Chạy test...'
    $thamSo = @('test', (Join-Path $goc 'FirstTests\FirstTests.csproj'), '--nologo', '--logger', 'console;verbosity=normal')
    if ($Loc) { $thamSo += @('--filter', $Loc) }
    & dotnet @thamSo
    $ma = $LASTEXITCODE
}
finally {
    if ($p -and -not $p.HasExited) { Stop-Process -Id $p.Id -Force -Confirm:$false; $p.WaitForExit(10000) | Out-Null }
    foreach ($k in $cu.Keys) { [Environment]::SetEnvironmentVariable($k, $cu[$k]) }
    Write-Host 'Đã tắt web trên localhost.'
}
exit $ma
