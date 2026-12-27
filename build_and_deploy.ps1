param(
    [string]$GameDir = "D:\steam\steamapps\common\Suzerain",
    [switch]$SkipQuietChoiceEffects,
    [switch]$PackZip
)

$ErrorActionPreference = "Stop"

$ProjectDir = $PSScriptRoot
$Csproj = Join-Path $ProjectDir "SuzerainStoryGuide.csproj"
$DistDir = Join-Path $ProjectDir "dist"
$ReleaseDll = Join-Path $ProjectDir "bin\Release\SuzerainStoryGuide.dll"
$PluginTargetDir = Join-Path $GameDir "BepInEx\plugins\SuzerainStoryGuide"
$ArchivesDir = Resolve-Path (Join-Path $ProjectDir "..\archives") -ErrorAction SilentlyContinue

Write-Host "[1/4] Building SuzerainStoryGuide (Release)..." -ForegroundColor Cyan
dotnet build $Csproj -c Release -p:SuzerainDir="$GameDir" --nologo
if ($LASTEXITCODE -ne 0) {
    throw "dotnet build failed with exit code $LASTEXITCODE"
}

if (-not (Test-Path $ReleaseDll)) {
    throw "Build output not found: $ReleaseDll"
}

Write-Host "[2/4] Staging plugin to $PluginTargetDir ..." -ForegroundColor Cyan
New-Item -ItemType Directory -Force -Path $PluginTargetDir | Out-Null
Copy-Item -Path $ReleaseDll -Destination (Join-Path $PluginTargetDir "SuzerainStoryGuide.dll") -Force

if (-not $SkipQuietChoiceEffects) {
    $ceCfg = Join-Path $GameDir "BepInEx\config\ChoiceEffects.cfg"
    if (Test-Path $ceCfg) {
        $raw = Get-Content -Path $ceCfg -Raw -Encoding UTF8
        if ($raw -match "(?m)^Enabled\s*=\s*true\s*$") {
            Write-Host "[3/4] Setting ChoiceEffects default Enabled = false for clean novel-reading mode (still toggleable via F8)..." -ForegroundColor Cyan
            $updated = [regex]::Replace($raw, "(?m)^Enabled\s*=\s*true\s*$", "Enabled = false")
            [System.IO.File]::WriteAllText($ceCfg, $updated, (New-Object System.Text.UTF8Encoding($false)))
        } else {
            Write-Host "[3/4] ChoiceEffects.cfg already quiet or customized." -ForegroundColor DarkGray
        }
    } else {
        Write-Host "[3/4] ChoiceEffects.cfg not found yet; skipping quiet toggle." -ForegroundColor DarkGray
    }
}

if ($PackZip) {
    Write-Host "[4/4] Packaging release archive (excluding DEVLOG.md)..." -ForegroundColor Cyan
    if (Test-Path $DistDir) { Remove-Item -Recurse -Force $DistDir }
    $stagePlugin = Join-Path $DistDir "BepInEx\plugins\SuzerainStoryGuide"
    New-Item -ItemType Directory -Force -Path $stagePlugin | Out-Null
    Copy-Item -Path $ReleaseDll -Destination (Join-Path $stagePlugin "SuzerainStoryGuide.dll") -Force

    if (-not $ArchivesDir) {
        $targetArchiveDir = Join-Path (Split-Path $ProjectDir -Parent) "archives"
        New-Item -ItemType Directory -Force -Path $targetArchiveDir | Out-Null
    } else {
        $targetArchiveDir = $ArchivesDir.Path
    }
    $zipPath = Join-Path $targetArchiveDir "SuzerainStoryGuide-v1.0.0.zip"
    if (Test-Path $zipPath) { Remove-Item -Force $zipPath }
    Compress-Archive -Path (Join-Path $DistDir "*") -DestinationPath $zipPath -CompressionLevel Optimal
    Write-Host "Packaged: $zipPath" -ForegroundColor Green
} else {
    Write-Host "[4/4] Deployment complete!" -ForegroundColor Green
}
