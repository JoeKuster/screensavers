[CmdletBinding()]
param(
    [Parameter(Mandatory)]
    [string] $Destination
)

$ErrorActionPreference = 'Stop'
$version = '1.0.3240.44'
$package = 'microsoft.web.webview2'
$uri = "https://api.nuget.org/v3-flatcontainer/$package/$version/$package.$version.nupkg"
$destinationPath = $ExecutionContext.SessionState.Path.GetUnresolvedProviderPathFromPSPath($Destination)
$temp = Join-Path ([IO.Path]::GetTempPath()) ('nexus-webview2-' + [guid]::NewGuid())
$null = New-Item -ItemType Directory -Path $temp

try {
    $archive = Join-Path $temp 'sdk.zip'
    $sdk = Join-Path $temp 'sdk'
    # Windows PowerShell may not default to TLS 1.2 on a newly provisioned host.
    $protocols = [Net.ServicePointManager]::SecurityProtocol
    try {
        [Net.ServicePointManager]::SecurityProtocol = $protocols -bor [Net.SecurityProtocolType]::Tls12
        Invoke-WebRequest -Uri $uri -OutFile $archive -UseBasicParsing -TimeoutSec 120
    }
    finally {
        [Net.ServicePointManager]::SecurityProtocol = $protocols
    }
    Expand-Archive -LiteralPath $archive -DestinationPath $sdk
    $managed = @('Microsoft.Web.WebView2.Core.dll', 'Microsoft.Web.WebView2.WinForms.dll')
    $framework = @('lib/net462', 'lib/net45') | Where-Object {
        (Test-Path -LiteralPath (Join-Path $sdk "$_/$($managed[0])") -PathType Leaf) -and
        (Test-Path -LiteralPath (Join-Path $sdk "$_/$($managed[1])") -PathType Leaf)
    } | Select-Object -First 1
    if (-not $framework) {
        throw 'The SDK package does not contain the expected .NET Framework assemblies.'
    }

    $sources = @(
        (Join-Path $sdk "$framework/$($managed[0])")
        (Join-Path $sdk "$framework/$($managed[1])")
        (Join-Path $sdk 'runtimes/win-x64/native/WebView2Loader.dll')
    )

    # Hashes from the official NuGet package for this version and architecture.
    $hashes = @{
        'Microsoft.Web.WebView2.Core.dll' = '7c269af2b6ff690bcb65d7812db82843112b9bc0dcdf5b304e99255996a8c1b4'
        'Microsoft.Web.WebView2.WinForms.dll' = '4f5d619636a3121bf5f35cc5d1111196be62ae2ef568318cd07b9c02c3f7a3b9'
        'WebView2Loader.dll' = '1f278b330448cefccfbc2691fae525b9dfd47e4768f1286857e45ea0df07ff3f'
    }
    $pending = foreach ($source in $sources) {
        $name = [IO.Path]::GetFileName($source)
        $expected = $hashes[$name]
        if ((Get-FileHash -LiteralPath $source -Algorithm SHA256).Hash -ne $expected) {
            throw "The downloaded SDK library '$name' did not match its pinned SHA-256 hash."
        }
        $target = Join-Path $destinationPath $name
        if (Test-Path -LiteralPath $target) {
            if ((Get-FileHash -LiteralPath $target -Algorithm SHA256).Hash -ne $expected) {
                throw "A different file already exists at '$target'. Use a fresh folder."
            }
        }
        else {
            [pscustomobject]@{ Source = $source; Target = $target }
        }
    }

    $null = [IO.Directory]::CreateDirectory($destinationPath)
    foreach ($file in $pending) {
        $staged = Join-Path $destinationPath ('.webview2-' + [guid]::NewGuid() + '.tmp')
        try {
            [IO.File]::Copy($file.Source, $staged)
            [IO.File]::Move($staged, $file.Target)
        }
        finally {
            [IO.File]::Delete($staged)
        }
    }
    Write-Output "WebView2 $version x64 SDK files are ready in $destinationPath."
}
finally {
    [IO.Directory]::Delete($temp, $true)
}
