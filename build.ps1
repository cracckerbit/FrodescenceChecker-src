$ErrorActionPreference = 'Stop'
Push-Location $PSScriptRoot
try {
    dotnet restore FrodescenceChecker.csproj
    if ($LASTEXITCODE -ne 0) { throw 'Restore failed' }
    dotnet build FrodescenceChecker.csproj -c Release --no-restore -o dist
    if ($LASTEXITCODE -ne 0) { throw 'Build failed' }
    Get-FileHash dist/FrodescenceChecker.exe -Algorithm SHA256
} finally { Pop-Location }
