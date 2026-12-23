#Requires -Version 5.1
<#
    红果大屏 · 卸载脚本
    删除安装目录和桌面快捷方式，不触碰系统其它任何位置。
#>

$ErrorActionPreference = "SilentlyContinue"
$installDir = Join-Path $env:LOCALAPPDATA "HongGuoCast"
$lnkPath    = Join-Path ([Environment]::GetFolderPath("Desktop")) "红果大屏.lnk"

Write-Host ""
Write-Host "  红果大屏 · 卸载" -ForegroundColor Cyan
Write-Host ""

# 先结束正在运行的进程，否则文件删不掉
Get-Process -Name "红果大屏", "scrcpy" | Stop-Process -Force
Start-Sleep -Milliseconds 500

if (Test-Path $lnkPath) {
    Remove-Item -LiteralPath $lnkPath -Force
    Write-Host "  已删除桌面快捷方式" -ForegroundColor Green
}

if (Test-Path $installDir) {
    Remove-Item -LiteralPath $installDir -Recurse -Force
    Write-Host "  已删除安装目录：$installDir" -ForegroundColor Green
}

Write-Host ""
Write-Host "  卸载完成。手机上没有任何残留（scrcpy 不会在手机里留下 App）。" -ForegroundColor Gray
Write-Host ""
Read-Host "  按回车键退出"
