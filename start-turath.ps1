$env:DOTNET_CLI_TELEMETRY_OPTOUT = "1"
$Root = Split-Path -Parent $MyInvocation.MyCommand.Path
Set-Location $Root

if (-not (Test-Path (Join-Path $Root ".env"))) {
  Copy-Item (Join-Path $Root ".env.example") (Join-Path $Root ".env")
}

dotnet build (Join-Path $Root "Turath.csproj") --no-restore
if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }

dotnet exec (Join-Path $Root "bin\Debug\net10.0\Turath.dll")
