param([string]$Version='0.1.0')
$ErrorActionPreference='Stop'
$projectRoot=[IO.Path]::GetFullPath((Join-Path $PSScriptRoot '..'))
& node (Join-Path $PSScriptRoot 'verify-package.mjs')
if($LASTEXITCODE -ne 0){throw 'Package verification failed.'}
Add-Type -AssemblyName System.IO.Compression
function New-DeliveryZip([string]$Destination,[object[]]$Entries){
    if(Test-Path -LiteralPath $Destination){throw "Archive already exists: $Destination"}
    $stream=[IO.File]::Open($Destination,[IO.FileMode]::CreateNew)
    $zip=[IO.Compression.ZipArchive]::new($stream,[IO.Compression.ZipArchiveMode]::Create)
    try {
        foreach($entry in ($Entries | Sort-Object Name)){
            [IO.Compression.ZipFileExtensions]::CreateEntryFromFile($zip,$entry.Source,$entry.Name,[IO.Compression.CompressionLevel]::Optimal) | Out-Null
        }
    } finally {$zip.Dispose();$stream.Dispose()}
}
function Get-TreeEntries([string]$Relative,[string]$Prefix=$Relative){
    $folder=Join-Path $projectRoot $Relative
    foreach($file in Get-ChildItem -LiteralPath $folder -Recurse -File){
        if($file.Extension -in @('.import','.uid','.log')){continue}
        [pscustomobject]@{Source=$file.FullName;Name=($Prefix+'/'+[IO.Path]::GetRelativePath($folder,$file.FullName)).Replace('\','/')}
    }
}
function Get-FileEntry([string]$Relative){[pscustomobject]@{Source=(Join-Path $projectRoot $Relative);Name=$Relative.Replace('\','/')}}
$release=@(Get-TreeEntries 'artifacts\mods' 'mods')+@(Get-FileEntry 'README.md')+@(Get-FileEntry 'tools\install.ps1')
foreach($folder in @('docs','licenses','preview','evidence')){$release+=@(Get-TreeEntries $folder)}
$source=@()
foreach($folder in @('content','tools','docs','licenses','preview','evidence','src\SteelAlchemy\Core','src\SteelAlchemy\Game','src\SteelAlchemy\Generated','src\SteelAlchemy\Quality','src\SteelAlchemy\SteelAlchemy\scenes','src\SteelAlchemy\SteelAlchemy\localization')){$source+=@(Get-TreeEntries $folder)}
foreach($folder in @('atlases','card_art','characters','icons')){$source+=@(Get-TreeEntries ('src\SteelAlchemy\SteelAlchemy\images\'+$folder))}
foreach($file in @('README.md','package.json','.gitignore','src\SteelAlchemy\SteelAlchemy.csproj','src\SteelAlchemy\SteelAlchemy.json','src\SteelAlchemy\Directory.Build.props','src\SteelAlchemy\export_presets.cfg','src\SteelAlchemy\project.godot','src\SteelAlchemy\packages.lock.json','src\SteelAlchemy\local.props.example','src\SteelAlchemy\SteelAlchemy\mod_image.png')){$source+=@(Get-FileEntry $file)}
$releasePath=Join-Path $projectRoot "SteelAlchemy-$Version-Windows.zip"
$sourcePath=Join-Path $projectRoot "SteelAlchemy-$Version-Source.zip"
New-DeliveryZip $releasePath $release
New-DeliveryZip $sourcePath $source
foreach($archive in @($releasePath,$sourcePath)){
    $zip=[IO.Compression.ZipFile]::OpenRead($archive)
    try{if($zip.Entries.Count -eq 0){throw 'Empty archive'}; Write-Output "$([IO.Path]::GetFileName($archive)): $($zip.Entries.Count) entries"}finally{$zip.Dispose()}
}
Get-FileHash -LiteralPath $releasePath,$sourcePath -Algorithm SHA256 | ForEach-Object { "$($_.Hash.ToLower())  $([IO.Path]::GetFileName($_.Path))" } | Set-Content -LiteralPath (Join-Path $projectRoot 'SHA256SUMS.txt') -Encoding utf8
