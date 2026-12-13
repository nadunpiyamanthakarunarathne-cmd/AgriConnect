# Windows version of setup.sh. Run once after cloning: .\setup.ps1
if (-not (Test-Path AgriConnect.sln)) { dotnet new sln -n AgriConnect }
Get-ChildItem src -Recurse -Filter *.csproj | ForEach-Object { dotnet sln AgriConnect.sln add $_.FullName }
dotnet restore
Write-Host "Done. Start each project with: dotnet run --project src/<Name>"
