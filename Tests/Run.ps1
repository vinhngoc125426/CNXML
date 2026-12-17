param([string]$SqlFile, [switch]$WithDatabase)
$ErrorActionPreference = 'Stop'
Set-Location (Split-Path -Parent $PSScriptRoot)
$compiler = Join-Path ${env:ProgramFiles} 'Microsoft Visual Studio\2022\Community\MSBuild\Current\Bin\Roslyn\csc.exe'
$folder = Join-Path $PWD 'obj\XmlChecks'
[void][IO.Directory]::CreateDirectory($folder)
Copy-Item Schemas,Templates,Samples -Recurse -Destination $folder -Force
$exe = Join-Path $folder 'Checks.exe'
$files = (Get-ChildItem Forms,Database,Services,Utils,Tests -Filter '*.cs').FullName
& $compiler /nologo /target:exe /main:Checks /out:$exe @files
if ($LASTEXITCODE) { throw 'Compile failed' }
if (!$WithDatabase) {
    & $exe
    if ($LASTEXITCODE) { throw 'XML checks failed' }
    return
}
# Only the supplied shop schema and seed, never its CREATE DATABASE/USE statements.
$source = [IO.File]::ReadAllText((Resolve-Path -LiteralPath $SqlFile))
$schema = $source.Substring($source.IndexOf('CREATE TABLE DanhMuc'))
if ($schema -match '(?im)^\s*(USE|ALTER|DROP|EXEC|CREATE DATABASE|BACKUP|RESTORE)\b') { throw 'Unexpected SQL' }
$name = 'FruitXmlTest_' + [Guid]::NewGuid().ToString('N')
$base = 'Data Source=(localdb)\MSSQLLocalDB;Integrated Security=True;Pooling=False;Initial Catalog='
function Invoke-LocalCheck([string]$catalog, [string]$query) {
    $db = [System.Data.SqlClient.SqlConnection]::new($base + $catalog)
    try {
        $db.Open()
        $command = $db.CreateCommand()
        $command.CommandText = $query
        [void]$command.ExecuteNonQuery()
        $command.Dispose()
    } finally { $db.Dispose() }
}
Invoke-LocalCheck 'master' "CREATE DATABASE [$name]"
try {
    foreach ($batch in ($schema -split '(?im)^\s*GO\s*$')) {
        if ($batch.Trim()) { Invoke-LocalCheck $name $batch }
    }
    [IO.File]::WriteAllText("$exe.config", "<configuration><connectionStrings><add name='FruitShopDB' connectionString='$base$name'/></connectionStrings></configuration>")
    & $exe $name
    if ($LASTEXITCODE) { throw 'SQL checks failed' }
} finally {
    Invoke-LocalCheck 'master' "DROP DATABASE [$name]"
}
