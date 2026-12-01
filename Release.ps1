[CmdletBinding()]
param(
    [string]$CodebergLogin = 'codeberg.org'
)

$ErrorActionPreference = 'Stop'

if (-not (Get-Command dotnet -ErrorAction SilentlyContinue)) {
    throw 'dotnet SDK is required to build the release.'
}

if (-not (Get-Command tea -ErrorAction SilentlyContinue)) {
    throw 'tea (Codeberg/Gitea CLI) is required. Install it from https://gitea.com/gitea/tea and run "tea login add --url https://codeberg.org --name codeberg".'
}

if (-not (Get-Command git -ErrorAction SilentlyContinue)) {
    throw 'git is required to verify the working tree is clean.'
}

$gitStatus = git status --porcelain
if ($LASTEXITCODE -ne 0) {
    throw 'Failed to check git status.'
}
if (-not [string]::IsNullOrWhiteSpace($gitStatus)) {
    throw 'Working tree has uncommitted changes. Commit or stash them before releasing.'
}

$originUrl = git remote get-url origin 2>$null
if ($LASTEXITCODE -ne 0 -or $originUrl -notmatch 'codeberg\.org[:/](?<owner>[^/]+)/(?<repo>[^/.]+?)(\.git)?$') {
    throw "The 'origin' remote must point to a Codeberg repository (https://codeberg.org/<owner>/<repo>.git). Run Migrate.ps1 first."
}
$repoSlug = "$($Matches.owner)/$($Matches.repo)"

$projectRoot = $PSScriptRoot
$projectFiles = @(Get-ChildItem -LiteralPath $projectRoot -Filter '*.csproj' -File)
if ($projectFiles.Count -ne 1) {
    throw "Expected exactly one project file in $projectRoot."
}
$projectName = [System.IO.Path]::GetFileNameWithoutExtension($projectFiles[0].Name)
$metadataPath = Join-Path $projectRoot 'Metadata.json'
$metadata = Get-Content -Raw -Path $metadataPath | ConvertFrom-Json
$releaseName = $metadata.display_name
$version = $metadata.version

if ([string]::IsNullOrWhiteSpace($version)) {
    throw 'Metadata.json does not contain a version.'
}
if ([string]::IsNullOrWhiteSpace($releaseName)) {
    throw 'Metadata.json does not contain a display_name.'
}

$tag = "v$version"
$archive = Join-Path $projectRoot "bin\ReleasePack\net10.0\$projectName.zip"

foreach ($artifactDir in @((Join-Path $projectRoot 'bin'), (Join-Path $projectRoot 'obj'))) {
    if (Test-Path -LiteralPath $artifactDir) {
        Remove-Item -LiteralPath $artifactDir -Recurse -Force
    }
}

Push-Location $projectRoot
try {
    dotnet restore . --configfile NuGet.config
    if ($LASTEXITCODE -ne 0) {
        throw 'Dependency restore failed.'
    }

    dotnet publish . -c ReleasePack --no-restore -v:minimal -tl:off
    if ($LASTEXITCODE -ne 0) {
        throw 'Release build failed. Ensure Allumeria Demo is installed or set ALLUMERIA_GAME_DIR.'
    }

    if (-not (Test-Path -LiteralPath $archive)) {
        throw "Release archive was not created: $archive"
    }

    if (-not (git tag --list $tag)) {
        git tag -a $tag -m "$releaseName $version"
        if ($LASTEXITCODE -ne 0) {
            throw "Failed to create Git tag $tag."
        }
    }

    git push origin "refs/tags/$tag"
    if ($LASTEXITCODE -ne 0) {
        throw "Failed to push Git tag $tag to Codeberg."
    }

    $previousErrorActionPreference = $ErrorActionPreference
    $ErrorActionPreference = 'Continue'
    try {
        $releaseOutput = tea release create --repo $repoSlug --login $CodebergLogin --tag $tag --title "$releaseName $version" --asset $archive 2>&1
    }
    finally {
        $ErrorActionPreference = $previousErrorActionPreference
    }
    if ($LASTEXITCODE -ne 0) {
        if ($releaseOutput -match 'already a release for this tag') {
            throw "Codeberg release $tag already exists. Increase the version in Metadata.json before publishing."
        }
        throw "Codeberg release creation failed: $releaseOutput"
    }
    Write-Host $releaseOutput
}
finally {
    Pop-Location
}