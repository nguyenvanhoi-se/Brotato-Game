$ErrorActionPreference = 'Stop'
$workspacePath = [IO.Path]::GetFullPath('D:/LT game/Brotato_CD4').TrimEnd('\')
$cleanupRecord = [System.Collections.Generic.List[string]]::new()
function Remove-VerifiedWorkspacePath([string]$RelativePath) {
    $resolvedTarget = [IO.Path]::GetFullPath((Join-Path $workspacePath $RelativePath))
    if (-not $resolvedTarget.StartsWith($workspacePath + '\', [StringComparison]::OrdinalIgnoreCase)) { throw "Target escaped workspace: $resolvedTarget" }
    if (Test-Path -LiteralPath $resolvedTarget) {
        if ((Get-Item -LiteralPath $resolvedTarget -Force).Attributes -band [IO.FileAttributes]::ReparsePoint) { throw "Refusing reparse target: $resolvedTarget" }
        Remove-Item -LiteralPath $resolvedTarget -Recurse -Force
        $cleanupRecord.Add($resolvedTarget)
    }
}
$uninstallerPath = Join-Path $workspacePath '.e2e/vendor/desktop/installed/unins000.exe'
$altServerHome = [IO.Path]::GetFullPath('C:/Users/ADMIN/.alttester')
$expectedPrograms = @((Join-Path $workspacePath '.e2e/vendor/desktop/installed/AltTesterDesktop.exe'), (Join-Path $altServerHome 'Server/AltTesterServer.exe'))
Get-Process -Name 'AltTesterDesktop','AltTesterServer' -ErrorAction SilentlyContinue | ForEach-Object {
    if ($expectedPrograms -contains $_.Path) { Stop-Process -Id $_.Id }
}
if (Test-Path -LiteralPath $uninstallerPath) {
    $uninstallProcess = Start-Process -FilePath $uninstallerPath -ArgumentList @('/VERYSILENT','/SUPPRESSMSGBOXES','/NORESTART') -WindowStyle Hidden -Wait -PassThru
    if ($uninstallProcess.ExitCode -ne 0) { throw "Desktop uninstaller exit=$($uninstallProcess.ExitCode)" }
    $cleanupRecord.Add('Desktop uninstaller exit=0')
}
$clones = @('run-507_507z','run-6poqrdjq','run-dcfkgwad','run-q5m2tert','run-qjt0mu6h','run-sd83xq_8','run-snmd0spe')
foreach ($cloneName in $clones) {
    $clonePath = Join-Path $workspacePath ('.e2e/projects/' + $cloneName)
    if (-not (Test-Path -LiteralPath $clonePath)) { continue }
    $marker = Join-Path $clonePath '.brotato-e2e-clone'
    if (-not (Test-Path -LiteralPath $marker)) { throw "Missing clone marker: $cloneName" }
    if ((Get-Content -LiteralPath $marker -Raw).Trim() -ne $workspacePath) { throw "Unexpected clone owner: $cloneName" }
    if (-not (Test-Path -LiteralPath (Join-Path $clonePath 'Packages/com.alttester.sdk/package.json'))) { throw "Not a verified legacy SDK clone: $cloneName" }
    Remove-VerifiedWorkspacePath ('.e2e/projects/' + $cloneName)
}
$oldRuns = @('20_10-build-retry','20_10-regression','editor-defines-fix','final-verification','implementation-run','recovery-wave-build','restored-dependencies','verification-run')
foreach ($runName in $oldRuns) {
    $buildPath = Join-Path $workspacePath ('.e2e/reports/' + $runName + '/build')
    if (-not (Test-Path -LiteralPath $buildPath)) { continue }
    $buildManifest = Join-Path $buildPath 'BrotatoE2E.exe.e2e.json'
    if (Get-ChildItem -LiteralPath $buildPath -Force) {
        if (-not (Test-Path -LiteralPath $buildManifest)) { throw "Non-empty build without verified manifest: $buildPath" }
        if ((Get-Content -LiteralPath $buildManifest -Raw | ConvertFrom-Json).sdkVersion -ne '2.3.2') { throw "Not a legacy SDK build: $buildPath" }
    }
    Remove-VerifiedWorkspacePath ('.e2e/reports/' + $runName + '/build')
}
foreach ($relative in @('.e2e/sdk','.e2e/vendor/desktop','.e2e/vendor/desktop232','.e2e/vendor/server')) { Remove-VerifiedWorkspacePath $relative }
$exclusiveDeps = @('alttester','alttester_driver-2.3.2.dist-info','loguru','loguru-0.7.3.dist-info','deprecated','deprecated-3.0.0.dist-info','websocket','websocket_client-1.9.2.dist-info','ppadb','pure_python_adb-0.3.0.dev0.dist-info','win32_setctime','win32_setctime-1.2.0.dist-info','wrapt','wrapt-stubs','wrapt-2.5.1.dist-info','test_async','bin/wsdump.exe')
foreach ($dependency in $exclusiveDeps) { Remove-VerifiedWorkspacePath ('.e2e/deps/' + $dependency) }
foreach ($helper in @('finalize_evidence.py','resume_build.py','update_verification.py')) { Remove-VerifiedWorkspacePath ('.e2e/' + $helper) }
Remove-VerifiedWorkspacePath 'E2E/__pycache__'
if ($altServerHome -ne 'C:\Users\ADMIN\.alttester') { throw 'Unexpected host AltTester path' }
if (Test-Path -LiteralPath $altServerHome) {
    if ((Get-Item -LiteralPath $altServerHome -Force).Attributes -band [IO.FileAttributes]::ReparsePoint) { throw 'Unexpected AltTester reparse path' }
    Remove-Item -LiteralPath $altServerHome -Recurse -Force
    $cleanupRecord.Add($altServerHome)
}
$menuDirectory = [IO.Path]::GetFullPath('C:/ProgramData/Microsoft/Windows/Start Menu/Programs/AltTesterDesktop')
if ($menuDirectory -ne 'C:\ProgramData\Microsoft\Windows\Start Menu\Programs\AltTesterDesktop') { throw 'Unexpected Start Menu path' }
if (Test-Path -LiteralPath $menuDirectory) { Remove-Item -LiteralPath $menuDirectory -Recurse -Force; $cleanupRecord.Add($menuDirectory) }
$preferenceKey = 'HKCU:\Software\AltTester\AltTesterDesktop'
if (Test-Path -LiteralPath $preferenceKey) { Remove-Item -LiteralPath $preferenceKey -Recurse -Force; $cleanupRecord.Add($preferenceKey) }
$uninstallKey = 'HKLM:\Software\Microsoft\Windows\CurrentVersion\Uninstall\{0F7CB50B-F126-4152-8494-B7F38918129B}_is1'
if (Test-Path -LiteralPath $uninstallKey) {
    if ((Get-ItemProperty -LiteralPath $uninstallKey).DisplayName -ne 'AltTesterDesktop') { throw 'Unexpected uninstall identity' }
    Remove-Item -LiteralPath $uninstallKey -Recurse -Force
    $cleanupRecord.Add($uninstallKey)
}
@{removed=$cleanupRecord;preserved='Original Assets/Packages/ProjectSettings; pytest and shared dependencies; reports outside build; safety/recovery/backups'} | ConvertTo-Json -Depth 4 | Set-Content -LiteralPath (Join-Path $workspacePath '.e2e/backups/pre-independent-e2e-20261027/cleanup.json')
Write-Output ('Verified removed entries: ' + $cleanupRecord.Count)
