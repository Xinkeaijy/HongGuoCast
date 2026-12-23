#Requires -Version 5.1
<#
    红果大屏 · 一键安装脚本
    ------------------------------------------------------------------
    用法（推荐）：
        右键本文件 → 使用 PowerShell 运行
    或者在 PowerShell 里执行：
        powershell -ExecutionPolicy Bypass -File .\install.ps1

    脚本会做四件事：
        1. 把程序安装到 %LOCALAPPDATA%\HongGuoCast
        2. 下载投屏核心 scrcpy（GitHub 直连失败会自动换国内镜像）
        3. 在桌面创建快捷方式
        4. 提示下一步怎么用

    卸载：运行 uninstall.ps1，或直接删除上面那个目录和桌面快捷方式。
#>

$ErrorActionPreference = "Stop"
$ProgressPreference = "SilentlyContinue"
[Net.ServicePointManager]::SecurityProtocol = [Net.SecurityProtocolType]::Tls12

$repoRoot   = Split-Path -Parent $MyInvocation.MyCommand.Definition
$installDir = Join-Path $env:LOCALAPPDATA "HongGuoCast"
$scrcpyVer  = "5.1"
$zipName    = "scrcpy-win64-v$scrcpyVer.zip"
$relPath    = "Genymobile/scrcpy/releases/download/v$scrcpyVer/$zipName"
$official   = "https://github.com/$relPath"
# 国内直连 GitHub 经常不通，所以镜像优先、官方兜底
$mirrors    = @(
    "https://gh-proxy.com/https://github.com/$relPath",
    "https://ghfast.top/https://github.com/$relPath",
    "https://ghproxy.net/https://github.com/$relPath",
    $official
)

function Step($m) { Write-Host ""; Write-Host "  ==> $m" -ForegroundColor Cyan }
function Ok($m)   { Write-Host "      $m" -ForegroundColor Green }
function Warn($m) { Write-Host "      $m" -ForegroundColor Yellow }
function Fail($m) { Write-Host "      $m" -ForegroundColor Red }

Write-Host ""
Write-Host "  ============================================" -ForegroundColor DarkCyan
Write-Host "   红果大屏 · 安装程序" -ForegroundColor White
Write-Host "   手机投屏到电脑看红果，老电脑也流畅" -ForegroundColor DarkGray
Write-Host "  ============================================" -ForegroundColor DarkCyan

try {
    # ---------------------------------------------------------------- 1
    Step "准备安装目录"
    if (-not (Test-Path $installDir)) {
        New-Item -ItemType Directory -Force -Path $installDir | Out-Null
    }
    Ok $installDir

    # ---------------------------------------------------------------- 2
    Step "安装主程序"
    $exeSrc = Join-Path $repoRoot "红果大屏.exe"
    $exeDst = Join-Path $installDir "红果大屏.exe"

    if (Test-Path $exeSrc) {
        Copy-Item -LiteralPath $exeSrc -Destination $exeDst -Force
        Ok "已复制预编译主程序"
    }
    else {
        Warn "仓库里没有预编译的 exe，正在从源码编译…"
        $csc = Join-Path $env:WINDIR "Microsoft.NET\Framework64\v4.0.30319\csc.exe"
        if (-not (Test-Path $csc)) { throw "找不到 C# 编译器（需要 .NET Framework 4.x），请改用预编译的 exe。" }
        $cs = Join-Path $repoRoot "src\RedFruitCast.cs"
        & $csc /nologo /target:winexe /out:"$exeDst" /codepage:65001 /optimize+ `
               /r:System.Windows.Forms.dll /r:System.Drawing.dll "$cs"
        if (-not (Test-Path $exeDst)) { throw "编译失败，请改用预编译的 exe。" }
        Ok "编译完成"
    }

    foreach ($extra in @("红果大屏.ico", "使用说明.txt")) {
        $p = Join-Path $repoRoot $extra
        if (Test-Path $p) { Copy-Item -LiteralPath $p -Destination $installDir -Force }
    }

    # ---------------------------------------------------------------- 3
    Step "安装投屏核心 scrcpy v$scrcpyVer"
    $scrcpyDir = Join-Path $installDir "scrcpy-win64-v$scrcpyVer"
    if (Test-Path (Join-Path $scrcpyDir "scrcpy.exe")) {
        Ok "已经装好了，跳过下载"
    }
    else {
        $zipPath = Join-Path $env:TEMP $zipName
        $downloaded = $false

        foreach ($url in $mirrors) {
            try {
                $host_ = ([Uri]$url).Host
                Write-Host "      尝试 $host_ …" -NoNewline
                if (Test-Path $zipPath) { Remove-Item $zipPath -Force }
                Invoke-WebRequest -Uri $url -OutFile $zipPath -UseBasicParsing -TimeoutSec 90
                $size = (Get-Item $zipPath).Length
                if ($size -gt 5MB) {
                    Write-Host " 成功（$([math]::Round($size/1MB,1)) MB）" -ForegroundColor Green
                    $downloaded = $true
                    break
                }
                Write-Host " 文件不完整" -ForegroundColor Yellow
            }
            catch {
                Write-Host " 失败" -ForegroundColor Yellow
            }
        }

        if (-not $downloaded) {
            throw "下载 scrcpy 失败。请手动下载 $official`n      解压后把 scrcpy-win64-v$scrcpyVer 文件夹放到：$installDir"
        }

        Expand-Archive -LiteralPath $zipPath -DestinationPath $installDir -Force
        Remove-Item -LiteralPath $zipPath -Force -ErrorAction SilentlyContinue

        if (-not (Test-Path (Join-Path $scrcpyDir "scrcpy.exe"))) {
            # 某些镜像会把内容多套一层目录，做一次兜底修正
            $found = Get-ChildItem -Path $installDir -Recurse -Filter "scrcpy.exe" -ErrorAction SilentlyContinue |
                     Select-Object -First 1
            if ($found) {
                $parent = Split-Path -Parent $found.FullName
                if ($parent -ne $scrcpyDir) {
                    if (Test-Path $scrcpyDir) { Remove-Item $scrcpyDir -Recurse -Force }
                    Move-Item -LiteralPath $parent -Destination $scrcpyDir -Force
                }
            }
        }
        Ok "投屏核心就位"
    }

    # ---------------------------------------------------------------- 4
    Step "创建桌面快捷方式"
    $desktop = [Environment]::GetFolderPath("Desktop")
    $lnkPath = Join-Path $desktop "红果大屏.lnk"
    $shell = New-Object -ComObject WScript.Shell
    $lnk = $shell.CreateShortcut($lnkPath)
    $lnk.TargetPath       = $exeDst
    $lnk.WorkingDirectory = $installDir
    $lnk.Description      = "手机投屏到电脑看红果，低配电脑也流畅"
    if (Test-Path (Join-Path $installDir "红果大屏.ico")) {
        $lnk.IconLocation = Join-Path $installDir "红果大屏.ico"
    }
    $lnk.Save()
    Ok $lnkPath

    # ---------------------------------------------------------------- 完成
    Write-Host ""
    Write-Host "  ============================================" -ForegroundColor Green
    Write-Host "   安装完成！" -ForegroundColor Green
    Write-Host "  ============================================" -ForegroundColor Green
    Write-Host ""
    Write-Host "   下一步：" -ForegroundColor White
    Write-Host "   1. 手机上打开 设置 → 关于手机 → 连点版本号 7 次" -ForegroundColor Gray
    Write-Host "   2. 进入 开发者选项，打开「USB 调试」" -ForegroundColor Gray
    Write-Host "   3. 插上数据线，手机弹窗点「允许」" -ForegroundColor Gray
    Write-Host "   4. 双击桌面「红果大屏」，点红色按钮" -ForegroundColor Gray
    Write-Host ""
    Write-Host "   安装位置：$installDir" -ForegroundColor DarkGray
    Write-Host "   详细说明：$installDir\使用说明.txt" -ForegroundColor DarkGray
    Write-Host ""

    $open = Read-Host "  现在打开程序吗？(Y/n)"
    if ($open -ne "n" -and $open -ne "N") { Start-Process -FilePath $exeDst }
}
catch {
    Write-Host ""
    Fail "安装失败：$($_.Exception.Message)"
    Write-Host ""
    Write-Host "  可以手动安装：把 红果大屏.exe、红果大屏.ico、使用说明.txt" -ForegroundColor Gray
    Write-Host "  和 scrcpy-win64-v$scrcpyVer 文件夹放在同一个目录里即可。" -ForegroundColor Gray
    Write-Host ""
    Read-Host "  按回车键退出"
    exit 1
}
