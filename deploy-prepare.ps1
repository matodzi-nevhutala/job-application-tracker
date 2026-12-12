# DEPLOY PREPARATION SCRIPT
# Run from the repository root:   .\deploy-prepare.ps1
# It does three things:
#   1. builds the React app (frontend\dist)
#   2. copies the build into the API's wwwroot folder, so the API can serve it
#   3. publishes the API (plus the React files) into a folder called "publish"
# The contents of "publish" are what you upload to the host.

$ErrorActionPreference = 'Stop'

Write-Host '1/3 Building the React app...' -ForegroundColor Cyan
Push-Location frontend
npm ci
npm run build
Pop-Location

Write-Host '2/3 Copying the build into JobTracker\wwwroot...' -ForegroundColor Cyan
if (Test-Path 'JobTracker\wwwroot') {
    Remove-Item 'JobTracker\wwwroot\*' -Recurse -Force
} else {
    New-Item -ItemType Directory 'JobTracker\wwwroot' | Out-Null
}
Copy-Item 'frontend\dist\*' 'JobTracker\wwwroot' -Recurse

Write-Host '3/3 Publishing the API...' -ForegroundColor Cyan
if (Test-Path 'publish') { Remove-Item 'publish' -Recurse -Force }
dotnet publish 'JobTracker\JobTracker.csproj' -c Release -o publish

Write-Host 'Done. Upload the contents of the "publish" folder to your host.' -ForegroundColor Green