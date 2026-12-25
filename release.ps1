[CmdletBinding()]
param([string]$CertThumbprint)
$ErrorActionPreference = 'Stop'
Push-Location $PSScriptRoot
try {
    & .\build.cmd test
    if ($LASTEXITCODE -ne 0) { throw 'Build or tests failed' }
    $exe = (Resolve-Path .\build\Obsidian.exe).Path
    if ($CertThumbprint) {
        if ($CertThumbprint -notmatch '^[A-Fa-f0-9]{40}$') { throw 'Expected certificate thumbprint' }
        $cert = @(Get-ChildItem Cert:\CurrentUser\My -CodeSigningCert | Where-Object {
            $_.HasPrivateKey -and $_.Thumbprint -eq $CertThumbprint
        })
        if ($cert.Count -ne 1) { throw 'No unique code signing certificate with private key' }
        $sig = Set-AuthenticodeSignature -FilePath $exe -Certificate $cert[0] -HashAlgorithm SHA256
        if ($sig.Status -ne 'Valid' -or (Get-AuthenticodeSignature $exe).Status -ne 'Valid') {
            throw 'Invalid signature'
        }
    }
    $files = @($exe, 'Guide-FR.txt', 'Guide-EN.txt', 'LICENSE')
    $zip = 'build\Obsidian-Mouse-Score-Windows-x64.zip'
    $files | ForEach-Object {
        (Get-FileHash -LiteralPath $_ -Algorithm SHA256).Hash + '  ' + (Split-Path $_ -Leaf)
    } | Set-Content -Path build\SHA256SUMS.txt -Encoding Ascii
    Compress-Archive -LiteralPath ($files + 'build\SHA256SUMS.txt') -DestinationPath $zip -Force
    $zipHash = (Get-FileHash -LiteralPath $zip -Algorithm SHA256).Hash
    $zipHash + '  ' + (Split-Path $zip -Leaf) | Set-Content -Path build\SHA256-ZIP.txt -Encoding Ascii
    Copy-Item -LiteralPath $zip -Destination Obsidian-Mouse-Score-Windows-x64.zip -Force
    $zipHash + '  Obsidian-Mouse-Score-Windows-x64.zip' | Set-Content -Path SHA256SUMS.txt -Encoding Ascii
    Get-Content build\SHA256-ZIP.txt
} finally {
    Pop-Location
}
