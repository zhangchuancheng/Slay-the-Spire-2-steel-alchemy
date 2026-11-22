param(
    [Parameter(Mandatory=$true)][string]$GamePath,
    [Parameter(Mandatory=$true)][string]$Godot,
    [string]$Dotnet='dotnet',
    [string]$Node='node',
    [switch]$Qa
)
$ErrorActionPreference='Stop'
$projectRoot=[IO.Path]::GetFullPath((Join-Path $PSScriptRoot '..'))
$source=Join-Path $projectRoot 'src\SteelAlchemy'
$gameRoot=(Resolve-Path -LiteralPath $GamePath).Path
if(-not (Test-Path -LiteralPath (Join-Path $gameRoot 'data_sts2_windows_x86_64\sts2.dll'))){throw 'Slay the Spire 2 assembly was not found.'}
$dotnetExe=(Get-Command $Dotnet -ErrorAction Stop).Source
$env:DOTNET_ROOT=Split-Path -Parent $dotnetExe
$env:PATH=$env:DOTNET_ROOT+';'+$env:PATH
$env:DOTNET_CLI_TELEMETRY_OPTOUT='1'
$env:Sts2Path=$gameRoot
$logs=Join-Path $projectRoot 'artifacts\build-logs'
New-Item -ItemType Directory -Path $logs -Force | Out-Null
foreach($script in @('generate-content.mjs','generate-scenes.mjs','generate-art-resources.mjs','validate-content.mjs')){
    & $Node (Join-Path $PSScriptRoot $script)
    if($LASTEXITCODE -ne 0){throw "Content step failed: $script"}
}
& $dotnetExe restore (Join-Path $source 'SteelAlchemy.csproj') --locked-mode "-p:Sts2Path=$gameRoot" *> (Join-Path $logs 'restore.log')
if($LASTEXITCODE -ne 0){throw "Restore failed. See $logs"}
& $Godot --headless --editor --path $source --import --quit *> (Join-Path $logs 'import.log')
if($LASTEXITCODE -ne 0){throw "Import failed. See $logs"}
& $Godot --headless --path $source --export-pack BasicExport '../../artifacts/mods/SteelAlchemy/SteelAlchemy.pck' *> (Join-Path $logs 'export.log')
if($LASTEXITCODE -ne 0){throw "Export failed. See $logs"}
# Export may build the assembly. Build the requested variant last.
$qaValue=if($Qa){'true'}else{'false'}
& $dotnetExe build (Join-Path $source 'SteelAlchemy.csproj') -c Release --no-restore "-p:Sts2Path=$gameRoot" "-p:SteelQa=$qaValue" *> (Join-Path $logs 'build.log')
if($LASTEXITCODE -ne 0){throw "Build failed. See $logs"}
$mod=Join-Path $projectRoot 'artifacts\mods\SteelAlchemy'
foreach($file in @('SteelAlchemy.dll','SteelAlchemy.pck','SteelAlchemy.json')){
    if((Get-Item -LiteralPath (Join-Path $mod $file)).Length -eq 0){throw "Empty build output: $file"}
}
Get-Content -LiteralPath (Join-Path $logs 'build.log') -Tail 8
Write-Output "Built $(if($Qa){'QA'}else{'release'}) package: $mod"
