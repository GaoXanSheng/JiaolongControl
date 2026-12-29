using System.IO;
using System.Runtime.InteropServices;
using System.Security.Principal;
using JiaoLongControl.Server.Core.Utils;
using Microsoft.Win32.TaskScheduler;

namespace JiaoLongControl.Server.Core.Controllers;

[ComVisible(true)]
[ClassInterface(ClassInterfaceType.AutoDual)]
public class AutoStartController
{
    private const string AppName = "JiaoLongControl";
    private static readonly Log Logger = Log.For<AutoStartController>();

    public CommandResult Enable()
    {
        try
        {
            RegisterTask();
            return new CommandResult(true, "已启用开机自启");
        }
        catch (Exception ex)
        {
            Logger.Error("启用开机自启失败", ex);
            return new CommandResult(false, $"启用开机自启失败: {ex.Message}");
        }
    }

    private static void RegisterTask()
    {
        string exePath = Environment.ProcessPath
                         ?? throw new InvalidOperationException("无法获取当前程序路径");
        string workDir = Path.GetDirectoryName(exePath) ?? string.Empty;
        string userId = WindowsIdentity.GetCurrent().Name;

        using var ts = new TaskService();
        var td = ts.NewTask();
        td.RegistrationInfo.Description = "JiaoLongControl AutoStart";
        td.Triggers.Add(new LogonTrigger
        {
            UserId = userId,
            Delay = TimeSpan.FromSeconds(10)
        });

        td.Actions.Add(new ExecAction(exePath, "--boot", workDir));
        td.Principal.UserId = userId;
        td.Principal.LogonType = TaskLogonType.InteractiveToken;
        td.Principal.RunLevel = TaskRunLevel.Highest;
        td.Settings.MultipleInstances = TaskInstancesPolicy.IgnoreNew;
        // 常驻托盘程序: 必须关闭默认 72 小时执行时限, 否则任务计划会在 3 天后终止进程
        td.Settings.ExecutionTimeLimit = TimeSpan.Zero;
        td.Settings.StartWhenAvailable = true;
        // TaskScheduler 库默认电池模式下禁止启动/切电池时停止, 显式关闭以支持笔记本电池场景
        td.Settings.DisallowStartIfOnBatteries = false;
        td.Settings.StopIfGoingOnBatteries = false;
        td.Settings.IdleSettings.StopOnIdleEnd = false;
        ts.RootFolder.RegisterTaskDefinition(
            AppName,
            td,
            TaskCreation.CreateOrUpdate,
            null,
            null,
            TaskLogonType.InteractiveToken
        );
        Logger.Info($"开机自启任务已写入: {exePath} --boot (用户: {userId})");
    }

    public CommandResult Disable()
    {
        try
        {
            using var ts = new TaskService();
            ts.RootFolder.DeleteTask(AppName, false);
            return new CommandResult(true, "已禁用开机自启");
        }
        catch (Exception ex)
        {
            Logger.Error("禁用开机自启失败", ex);
            return new CommandResult(false, $"禁用开机自启失败: {ex.Message}");
        }
    }

    public CommandResult IsEnabled()
    {
        try
        {
            using var ts = new TaskService();
            var task = ts.GetTask(AppName);
            return new CommandResult(true, task != null ? "开机自启已启用" : "开机自启未启用", task != null);
        }
        catch (Exception ex)
        {
            Logger.Warn($"读取开机自启状态失败: {ex.Message}");
            return new CommandResult(true, "开机自启未启用", false);
        }
    }

    /// <summary>
    /// 启动时校准已启用的自启任务: 程序被移动/更新到新路径, 或旧版任务缺少常驻设置时重新注册。
    /// 未启用时不创建任务。
    /// </summary>
    public void SyncIfEnabled()
    {
        try
        {
            using var ts = new TaskService();
            var task = ts.GetTask(AppName);
            if (task == null)
                return;

            var definition = task.Definition;
            var action = definition.Actions.OfType<ExecAction>().FirstOrDefault();
            var trigger = definition.Triggers.OfType<LogonTrigger>().FirstOrDefault();
            string currentExe = Environment.ProcessPath ?? string.Empty;
            string taskExe = action?.Path?.Trim('"') ?? string.Empty;
            bool stale = !string.Equals(taskExe, currentExe, StringComparison.OrdinalIgnoreCase)
                         || definition.Settings.ExecutionTimeLimit != TimeSpan.Zero
                         || string.IsNullOrEmpty(trigger?.UserId);
            if (stale)
            {
                Logger.Info($"开机自启任务路径或设置已过期 ({taskExe} -> {currentExe}), 重新注册");
                RegisterTask();
            }
        }
        catch (Exception ex)
        {
            Logger.Warn($"校准开机自启任务失败: {ex.Message}");
        }
    }
}
