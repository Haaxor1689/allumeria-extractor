$ErrorActionPreference = 'Stop'

# Usage: ./Run.ps1 [--out-data <dir>] [--out-assets <dir>]
# The game process inherits these env vars from the build, and the mod reads them at runtime.
for ($i = 0; $i -lt $args.Count; $i++) {
    $name = $args[$i]
    if ($name -notin '--out-data', '--out-assets') { throw "Unknown argument: $name" }
    if ($i + 1 -ge $args.Count) { throw "Missing value for $name" }
    $value = $ExecutionContext.SessionState.Path.GetUnresolvedProviderPathFromPSPath($args[++$i])
    if ($name -eq '--out-data') { $env:EXPORTER_DATA_PATH = $value } else { $env:EXPORTER_ASSETS_PATH = $value }
}

if (-not (Get-Command dotnet -ErrorAction SilentlyContinue)) {
    throw 'dotnet SDK is required to run the mod.'
}

Push-Location $PSScriptRoot
try {
    # -m:1 keeps the target in the entry MSBuild node so the game inherits the real console.
    dotnet build . -t:RunAllumeriaWithMod -m:1 -v:d -tl:off
    if ($LASTEXITCODE -ne 0) {
        throw 'Failed to build or start Allumeria with the mod.'
    }
}
finally {
    Pop-Location
}