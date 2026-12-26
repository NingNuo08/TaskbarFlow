# Keep Assets/TaskbarFlow.manifest's assemblyIdentity version in sync with Version.cs (AppInfo.FileVersion).
$versionFile = Join-Path $PSScriptRoot 'Version.cs'
$manifest = Join-Path $PSScriptRoot 'Assets\TaskbarFlow.manifest'
$m = [regex]::Match([IO.File]::ReadAllText($versionFile), 'FileVersion\s*=\s*"([^"]+)"')
if (-not $m.Success) { Write-Error 'AppInfo.FileVersion not found in Version.cs'; exit 1 }
$v = $m.Groups[1].Value
$text = [IO.File]::ReadAllText($manifest)
$new = [regex]::Replace($text, 'assemblyIdentity version="[^"]+"', 'assemblyIdentity version="' + $v + '"')
if ($new -ne $text) { [IO.File]::WriteAllText($manifest, $new, (New-Object System.Text.UTF8Encoding($false))) }
exit 0
