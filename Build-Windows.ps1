param([Parameter(Mandatory=$true)][string]$EditorPath)
$ErrorActionPreference='Stop'
$editor=Get-Item -LiteralPath $EditorPath
if($editor.Name -ne 'Unity.exe' -or -not (Test-Path -LiteralPath (Join-Path $editor.DirectoryName 'Data\Managed\UnityEngine'))){ throw 'Selecciona Unity.exe de un Editor, no Unity CLI ni Unity Hub.' }
$project=Join-Path $PSScriptRoot 'Unity'
New-Item -ItemType Directory -Path (Join-Path $project 'Builds') -Force | Out-Null
$log=Join-Path $project 'Builds\build.log'
& $editor.FullName -batchmode -nographics -quit -projectPath $project -executeMethod SignalVoid.Editor.ProjectSetup.BuildWindows -logFile $log
if($LASTEXITCODE -ne 0){ throw "Unity falló ($LASTEXITCODE). Revisa $log" }
$exe=Join-Path $project 'Builds\Windows\SignalVoid.exe'
if(-not (Test-Path -LiteralPath $exe)){throw "No se generó $exe. Revisa $log"}
Write-Output "Build generado: $exe"
