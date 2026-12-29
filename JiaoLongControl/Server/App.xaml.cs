using System.Diagnostics;
using System.Reflection;
using System.Windows;
using JiaoLongControl.Server.Core.Services;
using JiaoLongControl.Server.Core.Utils;
using JiaoLongControl.Server.Interop;

namespace JiaoLongControl.Server
{
    public partial class App : Application
    {
        private static Mutex? _mutex;
        private static int _cleaned;
        private readonly Log Logger = Log.For<App>();

        protected override void OnStartup(StartupEventArgs e)
        {
            LogSetup.Initialize();
            const string appName = "JiaoLongControl_Main_Instance";
            bool createdNew;
            _mutex = new Mutex(true, appName, out createdNew);
            if (!createdNew)
            {
                MessageBox.Show("程序已在运行中。", "提示", MessageBoxButton.OK, MessageBoxImage.Information);
                Current.Shutdown();
                return;
            }

            var version = "0.0.0";
            foreach (var attr in Assembly.GetExecutingAssembly()
                         .GetCustomAttributes<AssemblyMetadataAttribute>())
            {
                if (attr.Key == "AppVersion")
                {
                    version = attr.Value ?? "0.0.0";
                    break;
                }
            }

            ConfigSerializer.Initialize(version);

            PreWarmHardwareMonitor();

            // 全局异常兜底：任何未处理异常都记录日志，避免闪退后无迹可查
            AppDomain.CurrentDomain.UnhandledException += (_, args) =>
            {
                Logger.Fatal("AppDomain 未处理异常（应用即将终止）: " +
                             (args.ExceptionObject as Exception), args.ExceptionObject as Exception);
                Cleanup();
            };

            // UI 线程（Dispatcher）未处理异常：记录日志并阻止闪退
            DispatcherUnhandledException += (_, e) =>
            {
                Logger.Error("UI 线程未处理异常: " + e.Exception, e.Exception);
                e.Handled = true;
            };

            TaskScheduler.UnobservedTaskException += (_, e) =>
            {
                Logger.Error("未观察到的 Task 异常: " + e.Exception, e.Exception);
                e.SetObserved();
            };

            AppDomain.CurrentDomain.ProcessExit += (_, __) => Cleanup();

            base.OnStartup(e);

            // 启动时校准已启用的开机自启任务（程序路径变化/旧任务缺少常驻设置时自动修复）
            Bridge.Instance.AutoStart.SyncIfEnabled();

            bool startInTray = Environment.GetCommandLineArgs()
                .Any(arg => arg.Equals("--boot", StringComparison.OrdinalIgnoreCase)) &&
                Bridge.Instance.Config.App.BootMinimized;
            var mainWindow = new MainWindow(startInTray);

            // 隐藏启动（--boot + BootMinimized）不检查更新: 更新弹窗会阻塞托盘静默启动
            if (!startInTray)
            {
                Task.Run(async () =>
                {
                    var updater = new InnoUpdater(version);
                    await updater.CheckForUpdatesAsync();
                });
                mainWindow.Show();
            }
        }

        protected override void OnExit(ExitEventArgs e)
        {
            Cleanup();
            LogSetup.Shutdown();
            base.OnExit(e);
        }

        private void PreWarmHardwareMonitor()
        {
            _ = Task.Run(() =>
            {
                try
                {
                    var sw = Stopwatch.StartNew();
                    HardwareMonitorService.ReadCpu();
                    Logger.Info($"LHM prewarm: {sw.ElapsedMilliseconds}ms");
                }
                catch
                {
                }
            });
        }

        private void Cleanup()
        {
            if (Interlocked.Exchange(ref _cleaned, 1) != 0)
                return;
            try
            {
                Bridge.Instance.Fan.RemoveFanSpeed();
                Bridge.Instance.Dispose();
            }
            catch (Exception ex)
            {
                Logger.Error("Cleanup failed: " + ex.Message, ex);
            }
        }
    }
}