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

    $pending = foreach ($source in $sources) {
        $expected = (Get-FileHash -LiteralPath $source -Algorithm SHA256).Hash
        $target = Join-Path $destinationPath ([IO.Path]::GetFileName($source))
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
