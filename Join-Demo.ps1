$ErrorActionPreference = 'Stop'
$releaseFolder = $PSScriptRoot
$manifest = Get-Content -LiteralPath (Join-Path $releaseFolder 'Download-manifest.json') -Raw | ConvertFrom-Json
$archivePath = Join-Path $releaseFolder $manifest.archive
$extractPath = Join-Path $releaseFolder 'Extracted-Demo'
if (Test-Path -LiteralPath $archivePath) { throw 'The assembled ZIP already exists. Use it or choose a fresh download folder.' }
if (Test-Path -LiteralPath $extractPath) { throw 'Extracted-Demo already exists. Choose a fresh download folder.' }
foreach ($part in $manifest.parts) {
    $partPath = Join-Path $releaseFolder $part.file
    if (-not (Test-Path -LiteralPath $partPath)) { throw ('Missing download part ' + $part.file) }
    if ((Get-Item -LiteralPath $partPath).Length -ne $part.bytes) { throw ('Incomplete download ' + $part.file) }
    if ((Get-FileHash -LiteralPath $partPath -Algorithm SHA256).Hash.ToLowerInvariant() -ne $part.sha256) { throw ('Checksum mismatch ' + $part.file) }
}
$output = [IO.File]::Open($archivePath,[IO.FileMode]::CreateNew)
try {
    foreach ($part in $manifest.parts) {
        $inputPart = [IO.File]::OpenRead((Join-Path $releaseFolder $part.file))
        try { $inputPart.CopyTo($output) } finally { $inputPart.Dispose() }
    }
} finally { $output.Dispose() }
if ((Get-FileHash -LiteralPath $archivePath -Algorithm SHA256).Hash.ToLowerInvariant() -ne $manifest.archiveSha256) { throw 'Assembled archive checksum mismatch.' }
Add-Type -AssemblyName System.IO.Compression.FileSystem
[IO.Compression.ZipFile]::ExtractToDirectory($archivePath,$extractPath)
Write-Host 'Verified and extracted. Open Extracted-Demo\RoboGenesis-Demo\Open RoboGenesis.cmd'
