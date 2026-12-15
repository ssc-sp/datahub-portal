# appsettings.tests.ps1

Describe 'appsettings module' {
    BeforeAll {
        Import-Module "$PSScriptRoot/../appsettings.psm1" -Force

        # Fake Get-AzKeyVaultSecret global function to bypass an actual azure connection.
        function global:Get-AzKeyVaultSecret {
            param (
                [string] $VaultName,
                [string] $Name
            )
            # Return an object with a SecretValue that contains the SecureString
            return [PSCustomObject]@{
                SecretValue = ConvertTo-SecureString 'SuperSecretValue' -AsPlainText -Force
            }
        }
    }

    Describe 'Read-VaultSecret Function Tests' {
    It 'Should return the secret as a plain text string when valid vault and secretId are provided' {

        $result = Read-VaultSecret -vault 'TestVault' -secretId 'TestSecret'
        $result | Should -Be 'SuperSecretValue'
    }

    It "Throw an error when null or bad value is passed as the secureString" {
        { Read-VaultSecret -secretId 'TestSecret' } | Should -Throw
    }

}

    Describe 'Get-FSDHKeyVaultName Function Tests' {
        It 'Uses dev as the default environment' {
            $env:DataHub_ENVNAME = $null
            $vaultName = Get-FSDHKeyVaultName
            $vaultName | Should -Be 'g2dc-cto-fsdh-dev-kv'
        }

        It 'Uses a provided environment when passed in' {
            $vaultName = Get-FSDHKeyVaultName -Environment 'int'
            $vaultName | Should -Be 'g2dc-cto-fsdh-int-kv'
        }
    }

    Describe "Read-SecureString Function Tests" {
        It "Should convert a SecureString to a plain text string" {
            
            $plainText = "SuperSecretTestString"
            $secureString = ConvertTo-SecureString $plainText -AsPlainText -Force
            $result = Read-SecureString -secureString $secureString

            $result | Should -Be $plainText
        }

        It "Throw an error when null or bad value is passed as the secureString" {
            { Read-SecureString -securestring $null } | Should -Throw
        }
    }

    Describe 'Export-Settings secret handling' {
        It 'Throws when a Key Vault secret cannot be resolved' {
            $tempRoot = Join-Path $TestDrive 'export-settings'
            $projectFolder = Join-Path $tempRoot 'project'
            $templatePath = Join-Path $tempRoot 'appsettings.template.json'

            New-Item -ItemType Directory -Path $projectFolder -Force | Out-Null
            [System.IO.File]::WriteAllText($templatePath, '{"TestSetting":"@Microsoft.KeyVault(VaultName=test-vault;SecretName=test-secret)"}')

            Mock Connect-FSDHAzure { $true }
            Mock Read-VaultSecret {
                param(
                    [string]$vault,
                    [string]$secretId
                )

                if ($secretId -eq 'test-secret') {
                    throw "Error reading secret $secretId from vault $vault - No such host is known."
                }

                return 'dummy'
            }

            { Export-Settings -SourceFile $templatePath -Target AppSettings -Environment dev -ProjectFolder $projectFolder } | Should -Throw
        }

        It 'Replaces Azure placeholders from the active context' {
            $tempRoot = Join-Path $TestDrive 'export-settings-placeholders'
            $projectFolder = Join-Path $tempRoot 'project'
            $templatePath = Join-Path $tempRoot 'appsettings.template.json'
            $targetPath = Join-Path $projectFolder 'appsettings.json'

            New-Item -ItemType Directory -Path $projectFolder -Force | Out-Null
            [System.IO.File]::WriteAllText($templatePath, '{"AzureAd":{"Domain":"$domain","TenantId":"$tenantId","SubscriptionId":"$subscriptionId"}}')

            Mock Get-Module {
                [pscustomobject]@{ Name = 'Az.KeyVault' }
            } -ParameterFilter { $Name -eq 'Az.KeyVault' }
            Mock Import-Module {}
            Mock Get-AzContext {
                [pscustomobject]@{
                    Tenant = [pscustomobject]@{ Id = 'tenant-guid' }
                    Subscription = [pscustomobject]@{ Name = 'sub-name'; Id = 'subscription-guid' }
                    Account = [pscustomobject]@{ Id = 'user@example.com' }
                }
            }
            Mock Get-AzTenant {
                @([pscustomobject]@{ TenantId = 'tenant-guid' })
            }
            Mock Get-AzSubscription {
                @([pscustomobject]@{ Name = 'sub-name'; Id = 'subscription-guid' })
            }
            Mock Connect-AzAccount {}
            Mock Set-AzContext {}
            Mock dotnet {}

            Export-Settings -SourceFile $templatePath -Target AppSettings -Environment dev -ProjectFolder $projectFolder

            $output = Get-Content -Path $targetPath -Raw
            $output | Should -Match '"Domain": "163Ent.onmicrosoft.com"'
            $output | Should -Match '"TenantId": "tenant-guid"'
            $output | Should -Match '"SubscriptionId": "subscription-guid"'
        }
    }

    Describe 'Export-LaunchSettings' {
        It 'Resolves the database connection strings and preserves other launch settings' {
            $tempRoot = Join-Path $TestDrive 'launch-settings'
            $templatePath = Join-Path $tempRoot 'launchSettings.template.json'
            $targetPath = Join-Path $tempRoot 'launchSettings.json'
            New-Item -ItemType Directory -Path $tempRoot -Force | Out-Null
            $template = @'
{
  "profiles": {
    "Console Portal (Development DevDB)": {
      "environmentVariables": {
        "ConnectionStrings__datahub_mssql_project": "Server=tcp:@Microsoft.KeyVault(VaultName=test-$Environment-kv;SecretName=server);Initial Catalog=@Microsoft.KeyVault(VaultName=test-$Environment-kv;SecretName=projectdb)",
        "ConnectionStrings__datahub_mssql_metadata": "Server=tcp:@Microsoft.KeyVault(VaultName=test-$Environment-kv;SecretName=server);Database=@Microsoft.KeyVault(VaultName=test-$Environment-kv;SecretName=metadatadb)",
        "ASPNETCORE_ENVIRONMENT": "Development"
      }
    }
  }
}
'@
            [System.IO.File]::WriteAllText($templatePath, $template)

            Mock Connect-FSDHAzure { $true }
            Mock Read-VaultSecret {
                param([string]$vault, [string]$secretId)
                "$vault/$secretId-value"
            }

            Export-LaunchSettings -Environment int -SourceFile $templatePath -TargetFile $targetPath

            $result = Get-Content -LiteralPath $targetPath -Raw | ConvertFrom-Json
            $variables = $result.profiles.'Console Portal (Development DevDB)'.environmentVariables
            $variables.ConnectionStrings__datahub_mssql_project | Should -Be 'Server=tcp:test-int-kv/server-value;Initial Catalog=test-int-kv/projectdb-value'
            $variables.ConnectionStrings__datahub_mssql_metadata | Should -Be 'Server=tcp:test-int-kv/server-value;Database=test-int-kv/metadatadb-value'
            $variables.ASPNETCORE_ENVIRONMENT | Should -Be 'Development'
        }

        It 'Does not write output if a required profile is missing' {
            $tempRoot = Join-Path $TestDrive 'launch-settings-missing-profile'
            $templatePath = Join-Path $tempRoot 'launchSettings.template.json'
            $targetPath = Join-Path $tempRoot 'launchSettings.json'
            New-Item -ItemType Directory -Path $tempRoot -Force | Out-Null
            [System.IO.File]::WriteAllText($templatePath, '{"profiles":{}}')
            Mock Connect-FSDHAzure { $true }

            { Export-LaunchSettings -SourceFile $templatePath -TargetFile $targetPath } | Should -Throw '*profile is missing*'
            Test-Path -LiteralPath $targetPath | Should -BeFalse
        }
    }
}


