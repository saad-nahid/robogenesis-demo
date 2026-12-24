$ErrorActionPreference = 'Stop'
$compiler = Join-Path $env:WINDIR 'Microsoft.NET/Framework64/v4.0.30319/csc.exe'
if (-not (Test-Path -LiteralPath $compiler)) { throw 'The .NET Framework compiler is required to rebuild this Windows helper.' }
Push-Location $PSScriptRoot
try {
    $references = @('/r:System.Windows.Forms.dll', '/r:System.Drawing.dll', '/r:System.Net.Http.dll', '/r:System.IO.Compression.dll', '/r:System.IO.Compression.FileSystem.dll')
    & $compiler /nologo /target:winexe /platform:x64 /optimize+ /out:RoboGenesis-Setup.exe @references Setup.cs
    if ($LASTEXITCODE -ne 0) { throw 'Setup compilation failed.' }
    & $compiler /nologo /target:exe /platform:x64 /main:SetupTests /out:Setup.Tests.exe @references Setup.cs Setup.Tests.cs
    if ($LASTEXITCODE -ne 0) { throw 'Setup test compilation failed.' }
    & ./Setup.Tests.exe
    if ($LASTEXITCODE -ne 0) { throw 'Setup tests failed.' }
    Get-FileHash -LiteralPath RoboGenesis-Setup.exe -Algorithm SHA256
} finally { Pop-Location }
