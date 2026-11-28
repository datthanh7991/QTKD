param(
    [Parameter(Mandatory=$true)][ValidatePattern('^[0-9]+$')][string]$MSSV,
    [Parameter(Mandatory=$true)][string]$VideoPath,
    [string]$OutputDirectory = (Split-Path (Split-Path $PSScriptRoot -Parent) -Parent)
)
$ErrorActionPreference = 'Stop'
$root = Split-Path $PSScriptRoot -Parent
$video = Get-Item -LiteralPath $VideoPath
if ($video.PSIsContainer -or $video.Extension -ne '.mp4') { throw 'Provide a real MP4 file.' }
if (-not (Test-Path (Join-Path $root 'src/QTKD.Api/Migrations/QtkdDbContextModelSnapshot.cs'))) { throw 'Migration missing.' }
$dest = Join-Path $OutputDirectory "$MSSV.zip"
if (Test-Path -LiteralPath $dest) { throw "ZIP already exists: $dest. Rename or move it first." }
$stage = Join-Path ([IO.Path]::GetTempPath()) ("qtkd-th5-" + [guid]::NewGuid())
try {
    $null = New-Item -ItemType Directory -Path $stage
    $source = Join-Path $stage 'source'
    $null = New-Item -ItemType Directory -Path $source
    & robocopy $root $source /E /XD bin obj .git .vs .vscode /XF *.mp4 *.zip *.user *.suo *.log .env secrets.json appsettings.Local.json /R:1 /W:1 /NFL /NDL /NJH /NJS /NP | Out-Null
    if ($LASTEXITCODE -ge 8) { throw "Robocopy failed: $LASTEXITCODE" }
    Copy-Item -LiteralPath $video.FullName -Destination (Join-Path $stage "${MSSV}_th5.mp4")
    Add-Type -AssemblyName System.IO.Compression.FileSystem
    [IO.Compression.ZipFile]::CreateFromDirectory($stage, $dest)
    Write-Host "Created: $dest" -ForegroundColor Green
} finally {
    if (Test-Path -LiteralPath $stage) { Remove-Item -LiteralPath $stage -Recurse -Force }
}
