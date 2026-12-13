#!/usr/bin/env bash
# Creates the solution file and adds every project. Run once after cloning: ./setup.sh
set -e
[ -f AgriConnect.sln ] || dotnet new sln -n AgriConnect
for p in src/*/*.csproj; do dotnet sln AgriConnect.sln add "$p" 2>/dev/null || true; done
dotnet restore
echo "Done. Run ./run-all.sh to start the services."
