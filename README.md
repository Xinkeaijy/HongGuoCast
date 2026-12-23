# 红果大屏 · HongGuoCast

<img src="assets/banner.jpg" alt="红果大屏：手机上的短剧，投到电脑上看" width="100%">

> 把手机上的红果短剧投到电脑屏幕上看：**手机负责播放和解码，电脑只当显示器和音箱**。
> 8GB 内存的老笔记本也能满帧流畅，带声音，自动去黑边、自动全屏铺满。

<p>
  <img alt="platform" src="https://img.shields.io/badge/platform-Windows%2010%20%7C%2011-0078D4?style=flat-square">
  <img alt="license" src="https://img.shields.io/badge/license-MIT-green?style=flat-square">
  <img alt="scrcpy" src="https://img.shields.io/badge/scrcpy-5.1-orange?style=flat-square">
  <img alt="size" src="https://img.shields.io/badge/download-11MB-blue?style=flat-square">
</p>

> 📖 用手机看 Markdown 不方便？这里有一份[网页版说明](https://xinkeaijy.github.io/HongGuoCast/)，排版更适合直接读。

![界面预览](assets/preview.png)

---

## 为什么做这个

很多人的电脑配置不高，想在电脑上看红果，会遇到三个坑：

| 方案 | 问题 |
| --- | --- |
| 浏览器开网页版 | 一个标签页就吃几百 MB 内存，8GB 机器直接卡成幻灯片 |
| 装安卓模拟器 | 要开虚拟化、常驻后台，比浏览器更卡，风扇狂转 |
| 手机支架怼着看 | 屏幕小、脖子疼 |

**思路上换一下就好了**：让手机继续负责解码播放（手机的解码芯片本来就为这个而生），电脑只接收已经压好的视频流并显示出来。
这样电脑的负担从"渲染整个网页/运行整个安卓系统"降到"解码一路 1080p 视频"，i5 级别的老机器都毫无压力。

本项目把开源神器 [scrcpy](https://github.com/Genymobile/scrcpy) 包了一层好用的中文界面，并额外解决了两件它本身不管的事：

1. **自动去黑边**：手机横屏放剧时，画面左右会各留一条黑边（2700×1224 的屏幕上通常各 260 像素左右）。投屏会把黑边一起搬到电脑上，全屏后上下左右全是黑框。
   本工具在每次投屏前会截一张手机屏幕，自动量出黑边并算出 `--crop` 参数，裁掉多余部分，剩下的正好是 16:9 纯画面，全屏即刻铺满。
2. **一键化**：检测设备、生成参数、启动投屏、在手机上拉起红果，全部一个按钮完成。

---

## 功能

- **一键投屏**：有线（推荐）/ 无线两种方式
- **声音同步**：手机声音从电脑音响输出（需要 Android 11 及以上）
- **自动去黑边**：投屏前自动测量并裁剪，全屏无黑边
- **自动全屏**：启动即铺满屏幕
- **三档画质**：流畅优先 / 平衡 / 清晰，低配电脑选"流畅优先"
- **自动拉起红果**：投屏成功后自动在手机上打开 App
- **保持常亮**：看剧时手机不熄屏
- **纯绿色**：解压即用，不写注册表，卸载删文件夹即可

---

## 环境要求

- Windows 10 / 11（64 位）
- 一台安卓手机，**Android 11 及以上**才能把声音一并传到电脑
  （更低版本可以投画面，没有声音，此时建议改用网页版）
- 一根能传输数据的 USB 线
- .NET Framework 4.6 以上（Win10/11 系统自带，无需额外安装）

> 亲测环境：RedmiBook 14 / i7-10510U / 8GB 内存 / 核显 + MX250，只剩余 1.3GB 可用内存时依然流畅。

---

## 安装

### 方式一：一句话交给 AI 助手

把下面这句话发给支持操作电脑的 AI 助手（豆包、Claude Desktop 等）：

```
豆包你好，帮我把 GitHub 上 Xinkeaijy/HongGuoCast 获取到本地，并在桌面创建快捷方式
```

### 方式二：克隆 + 运行安装脚本（推荐给会用命令行的人）

```powershell
git clone https://github.com/Xinkeaijy/HongGuoCast.git
cd HongGuoCast
powershell -ExecutionPolicy Bypass -File .\install.ps1
```

脚本会自动完成：复制主程序 → 下载投屏核心（GitHub 直连失败会自动切换国内镜像）→ 创建桌面快捷方式。

> 如果 `git clone` 卡住不动（国内直连 github.com 常见超时），把地址换成镜像即可：
>
> ```powershell
> git clone https://gh-proxy.com/https://github.com/Xinkeaijy/HongGuoCast.git
> ```

### 方式三：全手动

1. 下载本仓库，解压到任意目录（例如 `D:\红果大屏`）
2. 到 [scrcpy Releases](https://github.com/Genymobile/scrcpy/releases) 下载 `scrcpy-win64-v5.1.zip`，解压后把里面的 `scrcpy-win64-v5.1` 文件夹放到主程序同级目录
3. 双击 `红果大屏.exe`
4. 想放到桌面：右键 exe → 发送到 → 桌面快捷方式

最终目录结构应为：

```
红果大屏\
├── 红果大屏.exe
├── 红果大屏.ico
├── 使用说明.txt
└── scrcpy-win64-v5.1\
    ├── scrcpy.exe
    ├── adb.exe
    └── ...
```

---

## 使用

**第一次使用（只做一次，约 3 分钟）**

1. 手机打开开发者选项：`设置 → 关于手机 → 连续点「版本号」7 次`
2. 打开 `开发者选项 → USB 调试`
3. 用数据线连接电脑
4. 手机弹出「允许 USB 调试吗」时，勾选"始终允许"并确定
5. 在手机上把剧点开、横过来播放，然后双击桌面的「红果大屏」，点 **有线投屏（推荐）**

**之后每次**：插线 → 双击图标 → 点按钮，5 秒进入正题。

> 小技巧：看剧时按 `Alt + O` 让手机熄屏，投屏不受影响，更省电。

### 投屏窗口快捷键

修饰键默认是 **左 Alt**：

| 快捷键 | 作用 |
| --- | --- |
| `Alt + F` | 切换全屏 / 退出全屏 |
| `Esc` | 全屏状态下退出全屏（不退出投屏） |
| `Alt + H` | 手机主屏键 |
| `Alt + B` | 手机返回键 |
| `Alt + O` | 手机熄屏（投屏继续） |
| `Alt + P` | 手机电源键 |
| 鼠标左键 / 中键 | 点按 / 返回 |

---

## 常见问题

**投上去还有黑边，或者画面偏了**
请确认点投屏的那一刻，手机上正在**横屏播放**那部剧。黑边是播放器里才有的，停在列表页时量不准，重新点一次即可。程序每次投屏都会重新测量。

**有画面没有声音**
- 检查电脑音量、输出设备
- 手机是 Android 10 及以下的话，系统本身不支持把声音传给电脑，这是平台限制，不是本工具的 bug

**状态一直显示"未检测到手机"**
1. 换一根能传数据的线（很多线只能充电）
2. 确认 USB 调试已打开
3. 拔掉重插，注意看手机屏幕上的授权弹窗
4. 打开「设备管理器」，若有带感叹号的 Android 设备，需要装手机厂商的 USB 驱动

**画面卡顿**
在工具里把画质切到「流畅优先」，并关掉电脑上其它吃内存的程序。

**运行日志在哪**
程序目录下的 `运行日志.txt`，记录了黑边检测结果和完整启动参数，反馈问题时附上它最有帮助。

---

## 技术说明

- 核心投屏能力来自 [scrcpy](https://github.com/Genymobile/scrcpy) 5.1（Apache-2.0），运行时不修改手机系统，不安装任何 App 到手机
- 界面与自动化逻辑是 C# / WinForms 单文件实现（`src/RedFruitCast.cs`），约 500 行
- 去黑边的关键点：`--crop=width:height:x:y` 的坐标必须按**设备自然方向（竖屏）**表达，而截图是当前方向。手机横屏时要把宽高对调，并把"截图里的左黑边"映射成"自然方向里的 y 偏移"：

  ```csharp
  if (screenshotWidth > screenshotHeight) {
      cropWidth  = screenshotHeight;          // 自然宽度 = 截图高度
      cropHeight = rightEdge - leftEdge;      // 自然高度 = 截图有效宽度
      cropX = 0;
      cropY = leftEdge;                       // 截图左黑边 → 自然方向的 y
  }
  ```

- 左右黑边通常对称，若一侧被状态栏/悬浮球干扰导致测量偏差，脚本会用另一侧的值做对称校正

---

## 目录结构

```
HongGuoCast/
├── README.md
├── LICENSE
├── install.ps1            # 一键安装
├── uninstall.ps1          # 一键卸载
├── build.ps1              # 从源码重新编译 exe
├── 红果大屏.exe           # 主程序（预编译）
├── 红果大屏.ico
├── 使用说明.txt
├── 界面预览.png
├── assets/
│   └── preview.png
└── src/
    └── RedFruitCast.cs    # 全部源码
```

---

## 致谢

- [scrcpy](https://github.com/Genymobile/scrcpy) — Romain Vimont / Genymobile，Apache-2.0
- 所有被低配电脑折磨过的人

---

## 免责声明

本项目只是一个**屏幕镜像与显示工具**，不包含、不提供、不破解任何影视内容。
红果短剧的内容与版权归其平台方所有，请在你的个人设备上、按照平台的使用条款合法使用。
请勿将本项目用于任何商业用途或内容二次分发。

---

## License

[MIT](LICENSE)（仅覆盖本项目自身代码；scrcpy 部分遵循其 Apache-2.0 协议）
