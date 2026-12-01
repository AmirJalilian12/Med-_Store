[CmdletBinding()]
param([switch]$LinkExistingAccount, [switch]$UseExistingTestDatabase)

$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.Data
if ([string]::IsNullOrWhiteSpace($env:ConnectionStrings__DefaultConnection)) {
    throw 'Set ConnectionStrings__DefaultConnection for the test database in this terminal.'
}
try {
    $builder = [System.Data.SqlClient.SqlConnectionStringBuilder]::new($env:ConnectionStrings__DefaultConnection)
} catch {
    throw 'Invalid SQL Server connection string. Check the local setting without sharing it.'
}
$target = $builder.InitialCatalog
if ([string]::IsNullOrWhiteSpace($target) -or $target.Length -gt 128 -or $builder.AttachDBFilename -or $builder.UserInstance) {
    throw 'Specify the test database by name, without AttachDBFilename or User Instance.'
}
if ($UseExistingTestDatabase) {
    Write-Host ('Target SQL Server: {0} | Database: {1}' -f $builder.DataSource, $target)
    $confirmation = Read-Host 'Type the exact database name to confirm it contains test data only'
    if ($confirmation -cne $target) { throw 'Database name did not match. No connection was opened.' }
} elseif ($target -cne 'ClinicDemo') {
    throw 'The default target must be ClinicDemo. For an existing test database, use -UseExistingTestDatabase.'
}
if ($LinkExistingAccount -and $target -cne 'ClinicDemo') {
    throw 'Account linking is only available on ClinicDemo. No connection was opened.'
}

$login = $null
if ($LinkExistingAccount) {
    $inputMobile = (Read-Host 'Existing ClinicDemo login (09... or +989...)').Trim()
    if ($inputMobile -cmatch '^09[0-9]{9}$') { $login = '+98' + $inputMobile.Substring(1) }
    elseif ($inputMobile -cmatch '^\+989[0-9]{9}$') { $login = $inputMobile }
    else { throw 'Use ASCII digits and enter the existing login as 09... or +989....' }
}

$db = [System.Data.SqlClient.SqlConnection]::new($builder.ConnectionString)
try {
    $db.Open()
    $cmd = $db.CreateCommand()
    try {
        $cmd.CommandTimeout = 60
        $cmd.CommandText = [System.IO.File]::ReadAllText((Join-Path $PSScriptRoot 'Seed-ClinicDemo.sql'), [System.Text.Encoding]::UTF8)
        $cmd.Parameters.Add('@ExpectedDatabase', [System.Data.SqlDbType]::NVarChar, 128).Value = $target
        $parameter = $cmd.Parameters.Add('@DemoLogin', [System.Data.SqlDbType]::NVarChar, 16)
        if ($null -eq $login) { $parameter.Value = [DBNull]::Value }
        else { $parameter.Value = $login }
        $rows = $cmd.ExecuteReader()
        try {
            if (-not $rows.Read()) { throw 'The seed command returned no status.' }
            [pscustomobject]@{
                Database = $target
                DataInserted = $rows.GetBoolean(0)
                PatientLinkedNow = $rows.GetBoolean(1)
                SamplePatientId = $rows.GetInt32(2)
            }
        } finally { $rows.Dispose() }
    } finally { $cmd.Dispose() }
} finally { $db.Dispose() }
