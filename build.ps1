param(
    [ValidateSet("Debug", "Release")]
    [string]$Configuration = "Release"
)
$ErrorActionPreference = "Stop"
$msbuild = Join-Path $env:WINDIR "Microsoft.NET\Framework\v3.5\MSBuild.exe"
if (!(Test-Path -LiteralPath $msbuild)) { throw "Required .NET Framework build tools are not installed." }
$buildArgs = @((Join-Path $PSScriptRoot "Ciphera.sln"), "/t:Rebuild", "/p:Configuration=$Configuration", "/verbosity:minimal", "/nologo")
$buildArgs += "/toolsversion:3.5"
& $msbuild @buildArgs
if ($LASTEXITCODE -ne 0) { throw "Build failed with exit code $LASTEXITCODE." }
