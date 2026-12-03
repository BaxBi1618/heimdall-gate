$ErrorActionPreference = "Stop"

$appDir     = "C:\Apps\HeimdallGate"
$exePath    = Join-Path $appDir "HeimdallGate.exe"
$configPath = Join-Path $appDir "profiles.json"
$flagPath   = Join-Path $appDir "disable.flag"
$logPath    = Join-Path $appDir "logs\error.log"

if (-not (Test-Path $exePath)) {
    Write-Host "[FAIL] Brak pliku: $exePath" -ForegroundColor Red
    exit 1
}

$originalConfig = Get-Content $configPath -Raw -Encoding UTF8
$passed = 0
$failed = 0

function Assert-Test($name, [bool]$condition, $detail = "") {
    if ($condition) {
        Write-Host "[PASS] $name $detail" -ForegroundColor Green
        $script:passed++
    } else {
        Write-Host "[FAIL] $name $detail" -ForegroundColor Red
        $script:failed++
    }
}

function Run-Heimdall($timeoutMs = 5000) {
    $sw = [System.Diagnostics.Stopwatch]::StartNew()
    $proc = Start-Process -FilePath $exePath -WorkingDirectory "C:\Windows\System32" -PassThru
    $exited = $proc.WaitForExit($timeoutMs)
    $sw.Stop()

    if (-not $exited) {
        try { $proc.Kill() } catch {}
    }

    return [PSCustomObject]@{
        Exited    = $exited
        ElapsedMs = $sw.ElapsedMilliseconds
    }
}

try {
    # 1. Test kill-switcha (disable.flag)
    New-Item -Path $flagPath -ItemType File -Force | Out-Null
    $r1 = Run-Heimdall -timeoutMs 3000
    Remove-Item $flagPath -Force -ErrorAction SilentlyContinue
    Assert-Test "Kill-switch (disable.flag)" ($r1.Exited -and $r1.ElapsedMs -lt 1500) "($($r1.ElapsedMs) ms)"

    # 2. Test fail-open przy uszkodzonym profiles.json + zapis do error.log
    $logSizeBefore = if (Test-Path $logPath) { (Get-Item $logPath).Length } else { 0 }
    Set-Content -Path $configPath -Value "{ uszkodzony_json" -Encoding UTF8
    $r2 = Run-Heimdall -timeoutMs 3000
    $logSizeAfter = if (Test-Path $logPath) { (Get-Item $logPath).Length } else { 0 }
    Assert-Test "Fail-open (uszkodzony JSON)" ($r2.Exited -and ($logSizeAfter -gt $logSizeBefore)) "($($r2.ElapsedMs) ms, error.log +$($logSizeAfter - $logSizeBefore) B)"

    # 3. Test 3x auto-skip (2 s) + brak wiszacych procesow
    $jsonObj = $originalConfig | ConvertFrom-Json
    $timeoutProp = $jsonObj.PSObject.Properties | Where-Object { $_.Name -match "timeout|skip|seconds" } | Select-Object -First 1

    if ($null -ne $timeoutProp) {
        $jsonObj.$($timeoutProp.Name) = 2
        $jsonObj | ConvertTo-Json -Depth 10 | Set-Content -Path $configPath -Encoding UTF8

        $allClean = $true
        $times = @()
        for ($i = 1; $i -le 3; $i++) {
            $r3 = Run-Heimdall -timeoutMs 6000
            Start-Sleep -Milliseconds 300
            $lingering = Get-Process -Name "HeimdallGate" -ErrorAction SilentlyContinue
            if (-not $r3.Exited -or $null -ne $lingering) {
                $allClean = $false
            }
            $times += "$($r3.ElapsedMs)ms"
        }
        Assert-Test "Petla 3x auto-skip (2s) + brak wiszacych procesow" $allClean "($($times -join ', '))"
    } else {
        Write-Host "[SKIP] Nie znaleziono pola timera w profiles.json" -ForegroundColor Yellow
    }
}
finally {
    Set-Content -Path $configPath -Value $originalConfig -Encoding UTF8
    Remove-Item $flagPath -Force -ErrorAction SilentlyContinue
    Write-Host "`nWynik: $passed PASS, $failed FAIL (oryginalny profiles.json przywrocony)." -ForegroundColor Cyan
}