param([string]$GamePath='E:\SteamLibrary\steamapps\common\Slay the Spire 2')
$ErrorActionPreference='Stop'
$packageRoot=[IO.Path]::GetFullPath((Join-Path $PSScriptRoot '..'))
$source=Join-Path $packageRoot 'mods'
if(-not(Test-Path -LiteralPath $source)){$source=Join-Path $packageRoot 'artifacts\mods'}
$gameRoot=(Resolve-Path -LiteralPath $GamePath).Path
if(-not(Test-Path -LiteralPath (Join-Path $gameRoot 'SlayTheSpire2.exe'))){throw 'This is not a Slay the Spire 2 installation.'}
if(Get-Process -Name SlayTheSpire2 -ErrorAction SilentlyContinue){throw 'Close Slay the Spire 2 before installing.'}
foreach($name in @('BaseLib','BaseLibCompatibilityHelper','SteelAlchemy')){
    $folder=Join-Path $source $name
    $manifest=Join-Path $folder ($name+'.json')
    if(-not(Test-Path -LiteralPath $manifest)){throw "Missing packaged dependency: $name"}
    $target=Join-Path $gameRoot ('mods\'+$name)
    if((Test-Path -LiteralPath $target) -and $name -eq 'BaseLib'){
        $installed=Get-Content -LiteralPath (Join-Path $target 'BaseLib.json') -Raw | ConvertFrom-Json
        if(($installed.version -replace '^v','') -ne '3.4.8'){throw "Existing BaseLib $($installed.version) differs from tested 3.4.8. Preserve it and resolve dependency compatibility first."}
    }
    New-Item -ItemType Directory -Path $target -Force | Out-Null
    foreach($file in Get-ChildItem -LiteralPath $folder -File){Copy-Item -LiteralPath $file.FullName -Destination (Join-Path $target $file.Name) -Force}
}
Write-Output 'Installed Steel Alchemy and its pinned dependencies. Enable Mods in the game if this is your first mod.'
