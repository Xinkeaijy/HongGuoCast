#Requires -Version 5.1
<#
    红果大屏 · 从源码重新编译主程序
    产物：仓库根目录下的 红果大屏.exe（单文件，约 20 KB）
#>

$ErrorActionPreference = "Stop"
$repoRoot = Split-Path -Parent $MyInvocation.MyCommand.Definition
$csc = Join-Path $env:WINDIR "Microsoft.NET\Framework64\v4.0.30319\csc.exe"

if (-not (Test-Path $csc)) {
    Write-Host "  找不到 C# 编译器：$csc" -ForegroundColor Red
    Write-Host "  需要 Windows 自带的 .NET Framework 4.x" -ForegroundColor Gray
    exit 1
}

$src = Join-Path $repoRoot "src\RedFruitCast.cs"
$out = Join-Path $repoRoot "红果大屏.exe"

Write-Host ""
Write-Host "  编译中…" -ForegroundColor Cyan
& $csc /nologo /target:winexe /out:"$out" /codepage:65001 /optimize+ `
       /r:System.Windows.Forms.dll /r:System.Drawing.dll "$src"

if (Test-Path $out) {
    $kb = [math]::Round((Get-Item $out).Length / 1KB, 1)
    Write-Host "  编译成功：$out（$kb KB）" -ForegroundColor Green
}
else {
    Write-Host "  编译失败" -ForegroundColor Red
    exit 1
}
Write-Host ""
