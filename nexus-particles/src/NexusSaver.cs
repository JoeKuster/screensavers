using System;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.WinForms;

[assembly: AssemblyTitle("Nexus Particles")]
[assembly: AssemblyDescription("Personal Portal - Nexus Particles Screen Saver")]
[assembly: AssemblyProduct("Nexus Particles")]
[assembly: AssemblyVersion("1.1.0.0")]
[assembly: AssemblyFileVersion("1.1.0.0")]

namespace NexusScreenSaver {
    internal static class Native {
        [StructLayout(LayoutKind.Sequential)] internal struct Rect { public int L, T, R, B; }
        [StructLayout(LayoutKind.Sequential)] internal struct Input { public uint Size, Tick; }
        [DllImport("user32.dll")] internal static extern bool SetProcessDpiAwarenessContext(IntPtr context);
        [DllImport("user32.dll")] internal static extern bool IsWindow(IntPtr hwnd);
        [DllImport("user32.dll")] internal static extern bool GetClientRect(IntPtr hwnd, out Rect rect);
        [DllImport("user32.dll")] internal static extern IntPtr GetParent(IntPtr hwnd);
        [DllImport("user32.dll", SetLastError = true)] internal static extern IntPtr SetParent(IntPtr child, IntPtr parent);
        [DllImport("user32.dll")] internal static extern bool MoveWindow(IntPtr hwnd, int x, int y, int width, int height, bool repaint);
        [DllImport("user32.dll")] internal static extern bool GetLastInputInfo(ref Input input);
        internal static uint LastInput() {
            Input i = new Input { Size = 8 };
            return GetLastInputInfo(ref i) ? i.Tick : 0;
        }
    }

    internal static class Program {
        internal const string Title = "Nexus Particles";
        // Composite the decorative scene at logical display resolution. Windows
        // scales it to fill the output; this keeps software rendering off the AI GPU.
        internal static readonly IntPtr RenderDpiContext = new IntPtr(-1); // DPI_AWARENESS_CONTEXT_UNAWARE
        internal static readonly Color Backdrop = Color.FromArgb(5,5,16);
        internal static readonly string Root = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "NexusScreensaver");

        internal static string Scene() {
            using (Stream s = typeof(Program).Assembly.GetManifestResourceStream("Nexus.Scene"))
            using (var reader = new StreamReader(s)) return reader.ReadToEnd();
        }
        internal static Task<CoreWebView2Environment> EnvironmentForRendering() {
            // Use the existing Evergreen runtime in software rendering mode.
            var options = new CoreWebView2EnvironmentOptions("--disable-gpu --disable-background-networking");
            return CoreWebView2Environment.CreateAsync(null, Path.Combine(Root, "WebView2"), options);
        }
        internal static void Log(Exception error) {
            try {
                Directory.CreateDirectory(Root);
                File.WriteAllText(Path.Combine(Root, "last-error.txt"), DateTimeOffset.Now.ToString("o") + "\r\n" + error);
            } catch (IOException) {} catch (UnauthorizedAccessException) {}
        }

        [STAThread] private static int Main(string[] args) {
            try {
                Native.SetProcessDpiAwarenessContext(RenderDpiContext);
                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);
                string arg = args.Length > 0 ? args[0] : "/s";
                if (!arg.StartsWith("/") && !arg.StartsWith("-")) return 2;
                string[] cmd = arg.Substring(1).Split(new[] { ':' }, 2);
                switch (cmd[0].ToLowerInvariant()) {
                    case "s":
                        using (var saver = new SaverContext(IntPtr.Zero)) Application.Run(saver);
                        return 0;
                    case "p":
                        long parent;
                        if (!long.TryParse(cmd.Length == 2 ? cmd[1] : args.Length > 1 ? args[1] : "", NumberStyles.None, CultureInfo.InvariantCulture, out parent)) return 2;
                        var hwnd = new IntPtr(parent);
                        if (!Native.IsWindow(hwnd)) return 2;
                        using (var saver = new SaverContext(hwnd)) Application.Run(saver);
                        return 0;
                    case "c":
                        MessageBox.Show("Uses the Personal Portal's dark Nexus Particles scene.\nThere are no additional settings.", Title, MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return 0;
                    default: return 2;
                }
            } catch (Exception error) { Log(error); return 1; }
        }
    }

    internal sealed class SceneWindow : Form {
        private readonly IntPtr previewParent;
        private readonly WebView2 view;
        private bool firstNavigation = true;

        internal SceneWindow(IntPtr parent, Rectangle bounds) {
            previewParent = parent;
            Text = Program.Title;
            BackColor = Program.Backdrop;
            ShowInTaskbar = false;
            FormBorderStyle = FormBorderStyle.None;
            StartPosition = FormStartPosition.Manual;
            AutoScaleMode = AutoScaleMode.None;
            Bounds = bounds;
            TopMost = parent == IntPtr.Zero;
            view = new WebView2 { Dock = DockStyle.Fill, DefaultBackgroundColor = Program.Backdrop };
            Controls.Add(view);
        }

        protected override bool ShowWithoutActivation { get { return true; } }
        protected override CreateParams CreateParams {
            get {
                CreateParams p = base.CreateParams;
                if (previewParent != IntPtr.Zero) {
                    p.Parent = previewParent;
                    p.Style = (p.Style & ~unchecked((int)0x80000000)) | 0x40000000; // WS_CHILD, not WS_POPUP
                    p.ExStyle &= ~0x00040000; // not WS_EX_APPWINDOW
                }
                return p;
            }
        }

        internal async Task LoadAsync(CoreWebView2Environment env, string html) {
            await view.EnsureCoreWebView2Async(env);
            if (IsDisposed) return;
            CoreWebView2 core = view.CoreWebView2;
            core.Settings.AreDevToolsEnabled = false;
            core.Settings.AreDefaultContextMenusEnabled = false;
            core.Settings.AreBrowserAcceleratorKeysEnabled = false;
            core.Settings.IsZoomControlEnabled = false;
            core.Settings.IsStatusBarEnabled = false;
            core.Settings.IsWebMessageEnabled = false;
            core.Settings.AreHostObjectsAllowed = false;
            string navigationKind = "none";
            core.NavigationStarting += (s, e) => {
                bool embedded = e.Uri == "about:blank" || e.Uri.StartsWith("data:text/html", StringComparison.Ordinal);
                navigationKind = e.Uri == "about:blank" ? "about:blank" : embedded ? "embedded HTML" : "other";
                if (!firstNavigation || !embedded) e.Cancel = true;
                firstNavigation = false;
            };
            core.NewWindowRequested += (s,e) => e.Handled = true;
            core.DownloadStarting += (s,e) => e.Cancel = true;
            core.AddWebResourceRequestedFilter("*", CoreWebView2WebResourceContext.All);
            core.WebResourceRequested += (s,e) => {
                if (!e.Request.Uri.StartsWith("data:", StringComparison.Ordinal) && e.Request.Uri != "about:blank")
                    e.Response = env.CreateWebResourceResponse(null, 403, "Offline scene", "");
            };
            var navigation = new TaskCompletionSource<CoreWebView2NavigationCompletedEventArgs>();
            EventHandler<CoreWebView2NavigationCompletedEventArgs> onComplete = (s,e) => navigation.TrySetResult(e);
            core.NavigationCompleted += onComplete;
            core.NavigateToString(html);
            Task completed = await Task.WhenAny(navigation.Task, Task.Delay(12000));
            if (IsDisposed) return;
            core.NavigationCompleted -= onComplete;
            if (completed != navigation.Task) throw new InvalidOperationException("Nexus scene navigation timed out (" + navigationKind + ").");
            var response = await navigation.Task;
            if (!response.IsSuccess) throw new InvalidOperationException("Nexus scene navigation failed (" + navigationKind + ": " + response.WebErrorStatus + ").");
            string ready = await core.ExecuteScriptAsync("document.documentElement.dataset.renderer === 'canvas' && document.querySelector('canvas').width > 0");
            if (ready != "true") throw new InvalidOperationException("Nexus canvas did not initialize.");
        }

        protected override void WndProc(ref Message m) {
            if (m.Msg == 0x20 && previewParent == IntPtr.Zero) { // WM_SETCURSOR
                Cursor.Current = null;
                m.Result = new IntPtr(1);
                return;
            }
            base.WndProc(ref m);
        }
    }

    internal sealed class SaverContext : ApplicationContext {
        private readonly IntPtr parent;
        private readonly Timer timer = new Timer { Interval = 100 };
        private readonly Stopwatch age = Stopwatch.StartNew();
        private SceneWindow[] windows;
        private readonly uint initialInput = Native.LastInput();
        private bool exiting;
        private Rectangle previewSize;
        private bool cursorHidden;

        internal SaverContext(IntPtr previewParent) {
            parent = previewParent;
            if (parent == IntPtr.Zero) {
                var displays = Screen.AllScreens;
                windows = new SceneWindow[displays.Length];
                for (int i = 0; i < displays.Length; i++) windows[i] = new SceneWindow(parent, displays[i].Bounds);
                Cursor.Hide(); cursorHidden = true;
            } else {
                previewSize = PreviewBounds();
                windows = new[] { new SceneWindow(parent, previewSize) };
            }
            foreach (SceneWindow window in windows) {
                window.FormClosed += (s,e) => { if (!exiting) ExitThread(); };
                window.Show();
                if (parent != IntPtr.Zero && Native.GetParent(window.Handle) != parent) {
                    Native.SetParent(window.Handle, parent);
                    if (Native.GetParent(window.Handle) != parent)
                        throw new System.ComponentModel.Win32Exception(Marshal.GetLastWin32Error(), "Could not attach to the screen saver preview.");
                }
            }
            // Start renderer work on the UI message loop, after the window handles exist.
            windows[0].BeginInvoke(new Action(Initialize));
            timer.Tick += Poll;
            timer.Start();
        }

        private Rectangle PreviewBounds() {
            Native.Rect rect;
            return Native.GetClientRect(parent, out rect) ? new Rectangle(0,0,Math.Max(1, rect.R - rect.L),Math.Max(1, rect.B - rect.T)) : new Rectangle(0,0,1,1);
        }
        private async void Initialize() {
            try {
                var env = await Program.EnvironmentForRendering();
                if (exiting) return;
                string html = Program.Scene();
                var loads = new Task[windows.Length];
                for (int i = 0; i < windows.Length; i++) loads[i] = windows[i].LoadAsync(env, html);
                await Task.WhenAll(loads);
            } catch (Exception error) {
                if (!exiting) { Program.Log(error); ExitThread(); }
            }
        }
        private void Poll(object sender, EventArgs e) {
            if (parent == IntPtr.Zero) {
                uint current = Native.LastInput();
                if (age.ElapsedMilliseconds >= 500 && current != 0 && current != initialInput) ExitThread();
            } else if (!Native.IsWindow(parent)) ExitThread();
            else {
                Rectangle rect = PreviewBounds();
                if (previewSize != rect) {
                    previewSize = rect;
                    Native.MoveWindow(windows[0].Handle, 0, 0, rect.Width, rect.Height, true);
                }
            }
        }
        protected override void ExitThreadCore() {
            if (exiting) return;
            exiting = true;
            timer.Stop();
            foreach (SceneWindow window in windows) if (!window.IsDisposed) { window.Close(); window.Dispose(); }
            if (cursorHidden) { Cursor.Show(); cursorHidden = false; }
            base.ExitThreadCore();
        }
        protected override void Dispose(bool disposing) {
            if (disposing) { if (!exiting) ExitThreadCore(); timer.Dispose(); }
            base.Dispose(disposing);
        }
    }
}
