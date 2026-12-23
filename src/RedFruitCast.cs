using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Text;
using System.Threading;
using System.Windows.Forms;

namespace RedFruitCast
{
    internal static class Program
    {
        static string baseDir;
        static string scrcpyDir;
        static string adbPath;
        static string scrcpyPath;

        static Form form;
        static Label statusLabel;
        static ComboBox qualityBox;
        static CheckBox stayAwakeBox;
        static CheckBox onTopBox;
        static CheckBox autoCropBox;
        static CheckBox fullscreenBox;
        static Button btnUsb;
        static Button btnWifi;
        static Button btnStop;
        static Button btnRefresh;
        static TextBox logBox;

        static Process current;
        static string logPath;

        [System.Runtime.InteropServices.DllImport("user32.dll")]
        static extern bool SetProcessDPIAware();

        [STAThread]
        static void Main()
        {
            try { SetProcessDPIAware(); } catch { }
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            baseDir = AppDomain.CurrentDomain.BaseDirectory;
            scrcpyDir = Path.Combine(baseDir, "scrcpy-win64-v5.1");
            if (!Directory.Exists(scrcpyDir)) scrcpyDir = baseDir;
            adbPath = Path.Combine(scrcpyDir, "adb.exe");
            scrcpyPath = Path.Combine(scrcpyDir, "scrcpy.exe");

            logPath = Path.Combine(baseDir, "运行日志.txt");
            try { File.WriteAllText(logPath, ""); } catch { }

            BuildUi();
            Application.Run(form);
        }

        static void BuildUi()
        {
            form = new Form();
            form.Text = "红果大屏 · 手机投屏";
            form.ClientSize = new Size(474, 572);
            form.FormBorderStyle = FormBorderStyle.FixedSingle;
            form.MaximizeBox = false;
            form.StartPosition = FormStartPosition.CenterScreen;
            form.BackColor = Color.White;
            form.Font = new Font("Microsoft YaHei UI", 9F);
            form.Icon = SystemIcons.Application;

            Label title = new Label();
            title.Text = "红果大屏";
            title.Font = new Font("Microsoft YaHei UI", 17F, FontStyle.Bold);
            title.ForeColor = Color.FromArgb(20, 20, 20);
            title.SetBounds(18, 12, 300, 34);
            form.Controls.Add(title);

            Label sub = new Label();
            sub.Text = "手机负责播放，电脑只显示画面 —— 老电脑也能顺畅看";
            sub.ForeColor = Color.FromArgb(110, 110, 110);
            sub.SetBounds(20, 48, 430, 20);
            form.Controls.Add(sub);

            GroupBox g1 = new GroupBox();
            g1.Text = "  1. 手机连接  ";
            g1.SetBounds(16, 76, 442, 96);
            form.Controls.Add(g1);

            statusLabel = new Label();
            statusLabel.Text = "状态：正在检测…";
            statusLabel.Font = new Font("Microsoft YaHei UI", 10F, FontStyle.Bold);
            statusLabel.ForeColor = Color.FromArgb(120, 120, 120);
            statusLabel.SetBounds(14, 26, 300, 22);
            g1.Controls.Add(statusLabel);

            btnRefresh = new Button();
            btnRefresh.Text = "重新检测";
            btnRefresh.SetBounds(320, 22, 104, 28);
            btnRefresh.FlatStyle = FlatStyle.System;
            btnRefresh.Click += delegate { CheckDevice(); };
            g1.Controls.Add(btnRefresh);

            Label tip = new Label();
            tip.Text = "首次使用：手机「设置 → 关于手机 → 连点版本号7次」开启开发者选项，";
            tip.ForeColor = Color.FromArgb(130, 130, 130);
            tip.SetBounds(14, 54, 420, 18);
            g1.Controls.Add(tip);
            Label tip2 = new Label();
            tip2.Text = "再进入「开发者选项」打开「USB 调试」，插上数据线即可。";
            tip2.ForeColor = Color.FromArgb(130, 130, 130);
            tip2.SetBounds(14, 70, 420, 18);
            g1.Controls.Add(tip2);

            GroupBox g2 = new GroupBox();
            g2.Text = "  2. 显示设置  ";
            g2.SetBounds(16, 180, 442, 126);
            form.Controls.Add(g2);

            Label ql = new Label();
            ql.Text = "画质";
            ql.SetBounds(14, 27, 44, 22);
            g2.Controls.Add(ql);

            qualityBox = new ComboBox();
            qualityBox.DropDownStyle = ComboBoxStyle.DropDownList;
            qualityBox.SetBounds(62, 23, 200, 26);
            qualityBox.Items.Add("流畅优先（最省性能）");
            qualityBox.Items.Add("平衡（推荐）");
            qualityBox.Items.Add("清晰优先");
            qualityBox.SelectedIndex = 1;
            g2.Controls.Add(qualityBox);

            autoCropBox = new CheckBox();
            autoCropBox.Text = "自动去掉黑边";
            autoCropBox.Checked = true;
            autoCropBox.SetBounds(14, 58, 150, 24);
            g2.Controls.Add(autoCropBox);

            fullscreenBox = new CheckBox();
            fullscreenBox.Text = "启动后全屏";
            fullscreenBox.Checked = true;
            fullscreenBox.SetBounds(180, 58, 150, 24);
            g2.Controls.Add(fullscreenBox);

            stayAwakeBox = new CheckBox();
            stayAwakeBox.Text = "保持手机常亮";
            stayAwakeBox.Checked = true;
            stayAwakeBox.SetBounds(14, 88, 150, 24);
            g2.Controls.Add(stayAwakeBox);

            onTopBox = new CheckBox();
            onTopBox.Text = "投屏窗口置顶";
            onTopBox.Checked = false;
            onTopBox.SetBounds(180, 88, 150, 24);
            g2.Controls.Add(onTopBox);

            btnUsb = MakeButton("有线投屏（推荐）", 16, 320, 210, 50, Color.FromArgb(228, 61, 61));
            btnUsb.Click += delegate { StartCast(null); };
            form.Controls.Add(btnUsb);

            btnWifi = MakeButton("无线投屏", 234, 320, 130, 50, Color.FromArgb(64, 128, 220));
            btnWifi.Click += delegate { WifiFlow(); };
            form.Controls.Add(btnWifi);

            btnStop = MakeButton("停止", 372, 320, 86, 50, Color.FromArgb(120, 120, 120));
            btnStop.Enabled = false;
            btnStop.Click += delegate { StopCast(); };
            form.Controls.Add(btnStop);

            Label ll = new Label();
            ll.Text = "运行信息";
            ll.ForeColor = Color.FromArgb(90, 90, 90);
            ll.SetBounds(20, 384, 200, 20);
            form.Controls.Add(ll);

            logBox = new TextBox();
            logBox.Multiline = true;
            logBox.ReadOnly = true;
            logBox.ScrollBars = ScrollBars.Vertical;
            logBox.BackColor = Color.FromArgb(248, 248, 248);
            logBox.BorderStyle = BorderStyle.FixedSingle;
            logBox.Font = new Font("Consolas", 8.5F);
            logBox.SetBounds(18, 406, 438, 150);
            form.Controls.Add(logBox);

            form.FormClosing += delegate { StopCast(); };

            Log("工具就绪。先在手机上把剧点开播放（横过来看），再点「有线投屏」，去黑边最准。");
            if (!File.Exists(scrcpyPath)) Log("警告：未找到 scrcpy.exe，请确认目录结构完整。");
            CheckDevice();
        }

        static Button MakeButton(string text, int x, int y, int w, int h, Color back)
        {
            Button b = new Button();
            b.Text = text;
            b.SetBounds(x, y, w, h);
            b.FlatStyle = FlatStyle.Flat;
            b.FlatAppearance.BorderSize = 0;
            b.BackColor = back;
            b.ForeColor = Color.White;
            b.Font = new Font("Microsoft YaHei UI", 10.5F, FontStyle.Bold);
            b.Cursor = Cursors.Hand;
            return b;
        }

        static void Log(string msg)
        {
            if (logBox == null) return;
            string line = DateTime.Now.ToString("HH:mm:ss") + "  " + msg + Environment.NewLine;
            logBox.AppendText(line);
            try
            {
                if (logPath != null) File.AppendAllText(logPath, line);
            }
            catch { }
        }

        static void SafeLog(string msg)
        {
            try { form.BeginInvoke((MethodInvoker)delegate { Log(msg); }); } catch { }
        }

        static string RunAdb(string args, int timeoutMs)
        {
            try
            {
                ProcessStartInfo psi = new ProcessStartInfo(adbPath, args);
                psi.UseShellExecute = false;
                psi.CreateNoWindow = true;
                psi.RedirectStandardOutput = true;
                psi.RedirectStandardError = true;
                psi.StandardOutputEncoding = Encoding.UTF8;
                psi.StandardErrorEncoding = Encoding.UTF8;
                psi.WorkingDirectory = scrcpyDir;
                using (Process p = Process.Start(psi))
                {
                    string outp = p.StandardOutput.ReadToEnd();
                    string err = p.StandardError.ReadToEnd();
                    if (!p.WaitForExit(timeoutMs)) { try { p.Kill(); } catch { } }
                    return (outp + err).Trim();
                }
            }
            catch (Exception ex) { return "ERROR: " + ex.Message; }
        }

        static List<string> GetDevices()
        {
            List<string> list = new List<string>();
            string outp = RunAdb("devices", 8000);
            foreach (string raw in outp.Split('\n'))
            {
                string line = raw.Trim();
                if (line.Length == 0) continue;
                if (line.StartsWith("List of devices")) continue;
                if (line.StartsWith("*")) continue;
                string[] parts = line.Split('\t');
                if (parts.Length >= 2 && parts[1].Trim() == "device") list.Add(parts[0].Trim());
            }
            return list;
        }

        static void CheckDevice()
        {
            ThreadPool.QueueUserWorkItem(delegate
            {
                List<string> devices = GetDevices();
                form.BeginInvoke((MethodInvoker)delegate
                {
                    if (devices.Count == 0)
                    {
                        statusLabel.Text = "状态：未检测到手机";
                        statusLabel.ForeColor = Color.FromArgb(200, 60, 60);
                    }
                    else
                    {
                        statusLabel.Text = "状态：已连接 " + devices[0];
                        statusLabel.ForeColor = Color.FromArgb(40, 150, 70);
                    }
                });
            });
        }

        static byte[] CaptureScreen(string serial)
        {
            string tmp = Path.Combine(Path.GetTempPath(), "rfcast_shot.png");
            try
            {
                if (File.Exists(tmp)) File.Delete(tmp);
                RunAdb("-s " + serial + " shell screencap -p /sdcard/rfcast_shot.png", 20000);
                string r = RunAdb("-s " + serial + " pull /sdcard/rfcast_shot.png \"" + tmp + "\"", 25000);
                RunAdb("-s " + serial + " shell rm -f /sdcard/rfcast_shot.png", 8000);
                if (File.Exists(tmp) && new FileInfo(tmp).Length > 2000)
                {
                    byte[] b = File.ReadAllBytes(tmp);
                    File.Delete(tmp);
                    return b;
                }
                Log("取手机画面失败：" + r.Replace("\n", " ").Replace("\r", " "));
                return null;
            }
            catch (Exception ex)
            {
                Log("取手机画面异常：" + ex.Message);
                return null;
            }
        }

        // 分析手机截图里的纯黑边，返回 scrcpy --crop 参数
        static string ComputeCrop(string serial, out string info)
        {
            info = null;
            byte[] png = CaptureScreen(serial);
            if (png == null || png.Length < 2000) { info = "读取手机画面失败"; return null; }
            try
            {
                using (MemoryStream ms = new MemoryStream(png))
                using (Bitmap bmp = new Bitmap(ms))
                {
                    int w = bmp.Width;
                    int h = bmp.Height;
                    if (w < 100 || h < 100) return null;

                    int[] yS = new int[30];
                    int[] xS = new int[30];
                    for (int i = 0; i < 30; i++)
                    {
                        yS[i] = (int)(h * 0.06 + h * 0.88 * i / 29.0);
                        xS[i] = (int)(w * 0.06 + w * 0.88 * i / 29.0);
                    }

                    // 逐列/逐行判断是不是纯黑（几乎所有采样点都很暗）
                    bool[] colBlack = new bool[w];
                    for (int x = 0; x < w; x += 2)
                    {
                        int lit = 0;
                        for (int k = 0; k < 30; k++)
                        {
                            Color c = bmp.GetPixel(x, yS[k]);
                            if ((c.R + c.G + c.B) / 3 > 12) lit++;
                        }
                        colBlack[x] = lit <= 1;
                    }
                    bool[] rowBlack = new bool[h];
                    for (int y = 0; y < h; y += 2)
                    {
                        int lit = 0;
                        for (int k = 0; k < 30; k++)
                        {
                            Color c = bmp.GetPixel(xS[k], y);
                            if ((c.R + c.G + c.B) / 3 > 12) lit++;
                        }
                        rowBlack[y] = lit <= 1;
                    }

                    int L = 0; bool okL = false;
                    for (int x = 0; x < w; x += 2) { if (!colBlack[x]) { L = x; okL = true; break; } }
                    if (!okL) { info = "画面全黑，无法判断"; return null; }

                    int R = w - 1;
                    for (int x = w - 1; x >= 0; x -= 2) { if (!colBlack[x]) { R = x; break; } }

                    int T = 0;
                    for (int y = 0; y < h; y += 2) { if (!rowBlack[y]) { T = y; break; } }

                    int B = h - 1;
                    for (int y = h - 1; y >= 0; y -= 2) { if (!rowBlack[y]) { B = y; break; } }

                    L = Math.Min(L + 2, w - 2);
                    T = Math.Min(T + 2, h - 2);
                    R = Math.Max(R - 2, L + 2);
                    B = Math.Max(B - 2, T + 2);

                    int cw, ch, cx, cy;

                    // 左右黑边一般是对称的：一侧被状态栏、悬浮球、进度条干扰时，用另一侧的值修正
                    int lBar = L;
                    int rBar = w - 1 - R;
                    if (lBar > 8 && rBar < lBar / 2) rBar = lBar;
                    else if (rBar > 8 && lBar < rBar / 2) lBar = rBar;
                    L = lBar;
                    R = w - 1 - rBar;

                    if (w > h)
                    {
                        // 截图是横的：只处理左右黑边，crop 参数按设备自然方向（竖屏）表达，宽高对调
                        cw = h;             // 自然宽度 = 截图高度（整高保留）
                        ch = R - L;         // 自然高度 = 截图里有效画面的宽度
                        cx = 0;
                        cy = L;
                    }
                    else
                    {
                        cw = R - L;
                        ch = B - T;
                        cx = L;
                        cy = T;
                    }

                    cw -= cw % 2;
                    ch -= ch % 2;
                    if (cw < 64 || ch < 64) { info = "黑边范围异常，已忽略"; return null; }
                    if (cw >= w - 8 && ch >= h - 8) { info = "画面本身没有黑边"; return null; }

                    double ratio = (double)cw / ch;
                    if (ratio < 0.3 || ratio > 3.2) { info = "画面比例异常，未裁剪"; return null; }

                    info = string.Format("已去掉黑边：左{0} 右{1} 上{2} 下{3} → 画面 {4}x{5}（比例 {6}）",
                        L, w - 1 - R, T, h - 1 - B, cw, ch, Math.Round(ratio, 2));
                    return cw + ":" + ch + ":" + cx + ":" + cy;
                }
            }
            catch (Exception ex)
            {
                info = "分析画面失败：" + ex.Message;
                return null;
            }
        }

        static string[] BuildArgs(string serial, string crop)
        {
            List<string> a = new List<string>();
            if (!string.IsNullOrEmpty(serial)) { a.Add("-s"); a.Add(serial); }

            int idx = qualityBox.SelectedIndex;
            if (idx == 0) { a.Add("--max-size=1024"); a.Add("--max-fps=25"); a.Add("-b"); a.Add("4M"); }
            else if (idx == 1) { a.Add("--max-size=1600"); a.Add("--max-fps=30"); a.Add("-b"); a.Add("8M"); }
            else { a.Add("--max-size=1920"); a.Add("--max-fps=30"); a.Add("-b"); a.Add("12M"); }

            a.Add("--video-codec=h264");
            a.Add("--audio-buffer=80");
            a.Add("--window-title=红果大屏");
            if (!string.IsNullOrEmpty(crop)) a.Add("--crop=" + crop);
            if (fullscreenBox.Checked) a.Add("--fullscreen");
            if (stayAwakeBox.Checked) a.Add("--stay-awake");
            if (onTopBox.Checked) a.Add("--always-on-top");
            return a.ToArray();
        }

        static void StartCast(string serial)
        {
            if (current != null && !current.HasExited)
            {
                Log("已经在投屏中，请先点「停止」。");
                return;
            }

            List<string> devices = GetDevices();
            if (devices.Count == 0)
            {
                Log("没有检测到手机。请检查：数据线是否插好、手机是否已打开 USB 调试、手机弹窗是否点了「允许」。");
                MessageBox.Show("没有检测到手机。\n\n请确认：\n1. 数据线已插好（优先直连口，别用劣质延长线）\n2. 手机已打开「USB 调试」\n3. 手机弹出「允许 USB 调试吗」时点了允许",
                    "红果大屏", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                CheckDevice();
                return;
            }
            if (serial == null) serial = devices[0];

            string crop = null;
            if (autoCropBox.Checked)
            {
                Log("正在分析手机画面黑边…");
                string info;
                crop = ComputeCrop(serial, out info);
                if (info != null) Log(info);
            }

            string[] args = BuildArgs(serial, crop);
            Log("启动投屏：" + string.Join(" ", args));

            try
            {
                ProcessStartInfo psi = new ProcessStartInfo(scrcpyPath, string.Join(" ", args));
                psi.UseShellExecute = false;
                psi.CreateNoWindow = true;
                psi.WorkingDirectory = scrcpyDir;
                psi.RedirectStandardOutput = true;
                psi.RedirectStandardError = true;
                psi.StandardOutputEncoding = Encoding.UTF8;
                psi.StandardErrorEncoding = Encoding.UTF8;

                current = new Process();
                current.StartInfo = psi;
                current.EnableRaisingEvents = true;
                current.OutputDataReceived += delegate (object s, DataReceivedEventArgs e)
                {
                    if (e.Data != null) SafeLog(e.Data);
                };
                current.ErrorDataReceived += delegate (object s, DataReceivedEventArgs e)
                {
                    if (e.Data != null) SafeLog(e.Data);
                };
                current.Exited += delegate
                {
                    form.BeginInvoke((MethodInvoker)delegate
                    {
                        Log("投屏已结束。");
                        btnUsb.Enabled = true;
                        btnWifi.Enabled = true;
                        btnStop.Enabled = false;
                    });
                };
                current.Start();
                current.BeginOutputReadLine();
                current.BeginErrorReadLine();

                btnUsb.Enabled = false;
                btnWifi.Enabled = false;
                btnStop.Enabled = true;
                Log("投屏窗口已打开，声音从电脑音响输出。Alt+F 切全屏，Esc 退出全屏。");

                string serialForApp = serial;
                ThreadPool.QueueUserWorkItem(delegate
                {
                    Thread.Sleep(3500);
                    try
                    {
                        string r = RunAdb("-s " + serialForApp + " shell monkey -p com.phoenix.read -c android.intent.category.LAUNCHER 1", 15000);
                        if (r.IndexOf("No activities found", StringComparison.OrdinalIgnoreCase) >= 0)
                            SafeLog("手机上没找到红果 App，需要你自己点开一下。");
                        else
                            SafeLog("已在手机上打开红果，直接选剧开始看。");
                    }
                    catch { }
                });
            }
            catch (Exception ex)
            {
                Log("启动失败：" + ex.Message);
                MessageBox.Show("启动失败：" + ex.Message, "红果大屏");
            }
        }

        static void StopCast()
        {
            try
            {
                if (current != null && !current.HasExited)
                {
                    current.Kill();
                    Log("已停止投屏。");
                }
            }
            catch { }
        }

        static void WifiFlow()
        {
            List<string> devices = GetDevices();
            string ip = Prompt.Show("请输入手机的 IP 地址（手机 WiFi 设置里能看到，形如 192.168.1.23）", "无线投屏", "192.168.");
            if (string.IsNullOrEmpty(ip)) return;
            ip = ip.Trim();

            if (devices.Count > 0)
            {
                Log("检测到 USB 连接，正在切换到无线模式…");
                RunAdb("-s " + devices[0] + " tcpip 5555", 15000);
                Thread.Sleep(2000);
            }

            Log("正在连接 " + ip + ":5555 …");
            string res = RunAdb("connect " + ip + ":5555", 20000);
            Log(res);

            if (res.Contains("connected"))
            {
                Thread.Sleep(800);
                StartCast(ip + ":5555");
            }
            else
            {
                MessageBox.Show("无线连接失败。\n\n无线投屏需要先用 USB 线连接手机一次（用来打开无线调试端口），\n并且手机和电脑要连同一个 WiFi。\n\n如果之前从未连过，请先用「有线投屏」。",
                    "红果大屏", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }

    internal static class Prompt
    {
        public static string Show(string text, string caption, string def)
        {
            Form f = new Form();
            f.Text = caption;
            f.ClientSize = new Size(420, 150);
            f.FormBorderStyle = FormBorderStyle.FixedDialog;
            f.StartPosition = FormStartPosition.CenterScreen;
            f.MaximizeBox = false;
            f.MinimizeBox = false;
            f.Font = new Font("Microsoft YaHei UI", 9F);

            Label l = new Label();
            l.Text = text;
            l.SetBounds(16, 14, 390, 40);
            f.Controls.Add(l);

            TextBox t = new TextBox();
            t.Text = def;
            t.SetBounds(16, 58, 388, 26);
            f.Controls.Add(t);

            Button ok = new Button();
            ok.Text = "连接";
            ok.SetBounds(230, 98, 80, 30);
            ok.DialogResult = DialogResult.OK;
            f.Controls.Add(ok);

            Button cancel = new Button();
            cancel.Text = "取消";
            cancel.SetBounds(322, 98, 80, 30);
            cancel.DialogResult = DialogResult.Cancel;
            f.Controls.Add(cancel);

            f.AcceptButton = ok;
            f.CancelButton = cancel;
            return f.ShowDialog() == DialogResult.OK ? t.Text : null;
        }
    }
}
