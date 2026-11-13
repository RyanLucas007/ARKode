# Run from Windows PowerShell with .NET 10 SDK installed.
# ./scripts/Build-Release.ps1
$ErrorActionPreference = 'Stop'
Set-Location (Resolve-Path (Join-Path $PSScriptRoot '..'))

Write-Host 'Running ARKode smoke tests...' -ForegroundColor Cyan
dotnet run --project './Tests/ARKode.SmokeTests/ARKode.SmokeTests.csproj' --configuration Release
if ($LASTEXITCODE -ne 0) { throw 'Smoke tests failed.' }

Write-Host 'Publishing ARKode (Windows x64, single-file, framework-dependent)...' -ForegroundColor Cyan
dotnet publish './ARKode.csproj' -c Release -r win-x64 --self-contained false `
    -p:PublishSingleFile=true -p:PublishReadyToRun=false -p:DebugType=None `
    -o './release/win-x64'
if ($LASTEXITCODE -ne 0) { throw 'Publish failed.' }

Write-Host 'Build successful. Output: release/win-x64/ARKode.exe' -ForegroundColor Green
Write-Host 'Note: Requires the .NET 10 Desktop Runtime on the target PC.'
