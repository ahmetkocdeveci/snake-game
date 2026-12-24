param([switch]$Run)

$ErrorActionPreference = 'Stop'
$projectRoot = Split-Path $PSScriptRoot -Parent
$framework = Join-Path $env:WINDIR 'Microsoft.NET\Framework\v4.0.30319'
$compiler = Join-Path $framework 'vbc.exe'
if (-not (Test-Path -LiteralPath $compiler)) {
    throw 'Microsoft .NET Framework 4.8 gerekli. Windows 10/11 uzerinde .NET Framework 4.x etkin olmalidir.'
}

$output = Join-Path $projectRoot 'dist'
New-Item -ItemType Directory -Path $output -Force | Out-Null
$executable = Join-Path $output 'Snake_Game.exe'
$source = Join-Path $projectRoot 'Snake_Game'
$compilerArguments = @(
    '/nologo', '/target:winexe', '/optimize+', '/optionexplicit+',
    '/rootnamespace:Snake_Game', '/main:Snake_Game.Program',
    '/imports:Microsoft.VisualBasic,System,System.Collections,System.Collections.Generic,System.Drawing,System.Windows.Forms',
    '/reference:System.dll,System.Drawing.dll,System.Windows.Forms.dll',
    "/sdkpath:$framework", "/out:$executable",
    (Join-Path $source 'Program.vb'),
    (Join-Path $source 'Form1.vb'),
    (Join-Path $source 'Form1.Designer.vb'),
    (Join-Path $source 'My Project\AssemblyInfo.vb')
)
Write-Host 'Snake Game derleniyor...'
& $compiler @compilerArguments
if ($LASTEXITCODE -ne 0) { throw "Derleme basarisiz (kod: $LASTEXITCODE)." }
@'
<?xml version="1.0" encoding="utf-8"?>
<configuration>
  <startup><supportedRuntime version="v4.0" sku=".NETFramework,Version=v4.8" /></startup>
</configuration>
'@ | Set-Content -LiteralPath "$executable.config" -Encoding UTF8
Write-Host "Hazir: $executable"
if ($Run) { Start-Process -FilePath $executable -WorkingDirectory $output }
