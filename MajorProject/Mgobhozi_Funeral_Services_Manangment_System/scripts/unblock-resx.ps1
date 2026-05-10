param(
    [string]$ProjectRelativePath = 'Mgobhozi_Funeral_Services_Manangment_System'
)

# Resolve project folder (relative to script location or current dir)
try {
    $projectFolder = Resolve-Path -Path (Join-Path -Path (Get-Location) -ChildPath $ProjectRelativePath)
} catch {
    $projectFolder = Resolve-Path -Path $ProjectRelativePath -ErrorAction Stop
}

Write-Host "Scanning $projectFolder for .resx files..." -ForegroundColor Cyan

Get-ChildItem -Path $projectFolder -Recurse -Force -Include *.resx |
    ForEach-Object {
        $file = $_.FullName
        try {
            Unblock-File -Path $file -ErrorAction Stop
            Write-Host "Unblocked: $file" -ForegroundColor Green
        } catch {
            # Fallback: remove Zone.Identifier ADS if present
            $adsPath = "$file`:Zone.Identifier"
            if (Test-Path $adsPath) {
                Remove-Item -Path $adsPath -Force -ErrorAction SilentlyContinue
                Write-Host "Removed ADS: $adsPath" -ForegroundColor Green
            } else {
                Write-Host "Could not unblock: $file -- $($_.Exception.Message)" -ForegroundColor Yellow
            }
        }
    }

Write-Host "Done. Now open Visual Studio and run __Clean Solution__ then __Rebuild Solution__." -ForegroundColor Cyan