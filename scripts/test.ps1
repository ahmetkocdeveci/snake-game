$ErrorActionPreference = 'Stop'
& (Join-Path $PSScriptRoot 'build.ps1')
$projectRoot = Split-Path $PSScriptRoot -Parent
$framework = Join-Path $env:WINDIR 'Microsoft.NET\Framework\v4.0.30319'
$source = Join-Path $projectRoot 'Snake_Game'
$testExe = Join-Path $projectRoot 'dist\Snake_Game.Tests.exe'
$compilerArguments = @(
    '/nologo', '/target:exe', '/optionexplicit+', '/rootnamespace:Snake_Game',
    '/main:Snake_Game.TestCases',
    '/imports:Microsoft.VisualBasic,System,System.Collections,System.Collections.Generic,System.Drawing,System.Windows.Forms',
    '/reference:System.dll,System.Drawing.dll,System.Windows.Forms.dll',
    "/sdkpath:$framework", "/out:$testExe",
    (Join-Path $source 'Form1.vb'), (Join-Path $source 'Form1.Designer.vb'),
    (Join-Path $projectRoot 'tests\TestCases.vb')
)
& (Join-Path $framework 'vbc.exe') @compilerArguments
if ($LASTEXITCODE -ne 0) { throw 'Testler derlenemedi.' }
& $testExe
if ($LASTEXITCODE -ne 0) { throw 'Testler basarisiz.' }
