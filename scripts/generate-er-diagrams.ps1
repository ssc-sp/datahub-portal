<#
.SYNOPSIS
Generates Mermaid ER diagrams for the core and metadata Entity Framework models.

.PARAMETER IncludeEntityDocs
Also generates exhaustive per-entity Markdown documentation. By default, only
the two ER diagram Markdown files required by CI are generated.

.EXAMPLE
./scripts/generate-er-diagrams.ps1 -IncludeEntityDocs
#>
[CmdletBinding()]
param(
    [switch] $IncludeEntityDocs
)

$ErrorActionPreference = "Stop"

# Generated diagrams are written under the ignored artifacts directory so they
# remain local and are not committed to this repository.
$repositoryRoot = Split-Path -Parent $PSScriptRoot
$coreProject = Join-Path $repositoryRoot "Portal/src/Datahub.Core/Datahub.Core.csproj"
$coreAssembly = Join-Path $repositoryRoot "Portal/src/Datahub.Core/bin/Release/net10.0/Datahub.Core.dll"
$metadataAssembly = Join-Path $repositoryRoot "Portal/src/Datahub.Metadata/bin/Release/net10.0/Datahub.Metadata.dll"
$outputDirectory = Join-Path $repositoryRoot "artifacts/er-diagrams"
$coreEntityDocsDirectory = Join-Path $outputDirectory "core-entities"
$metadataEntityDocsDirectory = Join-Path $outputDirectory "metadata-entities"

function Invoke-DotNet {
    param(
        [Parameter(Mandatory)]
        [string[]] $Arguments
    )

    & dotnet $Arguments
    if ($LASTEXITCODE -ne 0) {
        throw "dotnet $($Arguments -join ' ') failed with exit code $LASTEXITCODE."
    }
}

Push-Location $repositoryRoot
try {
    Invoke-DotNet @("tool", "restore")
    Invoke-DotNet @("build", $coreProject, "--configuration", "Release")

    New-Item -ItemType Directory -Force -Path $outputDirectory | Out-Null

    $coreArguments = @(
        "tool", "run", "ef-docs", "--",
        "--assembly", $coreAssembly,
        "--context", "SqlServerDatahubContext",
        "--output", (Join-Path $outputDirectory "core-database.md")
    )

    $metadataArguments = @(
        "tool", "run", "ef-docs", "--",
        "--assembly", $metadataAssembly,
        "--context", "SqlServerMetadataDbContext",
        "--output", (Join-Path $outputDirectory "metadata-database.md")
    )

    if ($IncludeEntityDocs) {
        foreach ($entityDocsDirectory in @($coreEntityDocsDirectory, $metadataEntityDocsDirectory)) {
            if (Test-Path -LiteralPath $entityDocsDirectory) {
                Remove-Item -LiteralPath $entityDocsDirectory -Recurse -Force
            }
        }

        $coreArguments += @("--docs", $coreEntityDocsDirectory)
        $metadataArguments += @("--docs", $metadataEntityDocsDirectory)
    }
    else {
        $coreArguments += "--no-entity-docs"
        $metadataArguments += "--no-entity-docs"
    }

    Invoke-DotNet $coreArguments
    Invoke-DotNet $metadataArguments

    Write-Host "ER diagrams generated in: $outputDirectory"
    if ($IncludeEntityDocs) {
        Write-Host "Core entity documentation generated in: $coreEntityDocsDirectory"
        Write-Host "Metadata entity documentation generated in: $metadataEntityDocsDirectory"
    }
    else {
        Write-Host "Use -IncludeEntityDocs to also generate exhaustive per-entity documentation."
    }
}
finally {
    Pop-Location
}
