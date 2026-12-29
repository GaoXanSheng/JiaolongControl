using JiaoLongControl.Server.Interop;

namespace JiaoLongControl.Server.Core.Utils;

public class SelfStart
{
    private static readonly Log Logger = Log.For<SelfStart>();

    public SelfStart()
    {
        var bridge = Bridge.Instance;
        Run("风扇自动控制", () =>
        {
            if (bridge.Config.App.BootAdvancedFanControlSystem)
                LogResult("风扇自动控制", bridge.AutoFan.Start());
        });
        Run("CPU 参数", () =>
        {
            if (bridge.Config.App.BootAdvancedCPUSystem) CPU();
        });
        Run("GPU 参数", () =>
        {
            if (bridge.Config.App.BootAdvancedGPUSystem) GPU();
        });
        Run("Ryzen SMU Curve Optimizer", () =>
        {
            if (!bridge.Config.App.BootSetRyzenSmuCurveOptimizerAll) return;
            if (bridge.Config.App.BootSetRyzenSmuCurveOptimizerPerCore)
            {
                // 分核模式：逐核写入已保存的偏移（含0值，用于重置之前应用的偏移）；列表为空时不写入
                var perCore = bridge.Config.Smu.CurveOptimizerPerCore;
                for (int i = 0; i < perCore.Count; i++)
                    LogResult($"Curve Optimizer 核心 {i}", bridge.RyzenSmu.SetCurveOptimizerPerCore((uint)i, perCore[i]));
            }
            else
            {
                LogResult("Curve Optimizer 全核", bridge.RyzenSmu.SetCurveOptimizerAll(bridge.Config.Smu.CurveOptimizerAll));
            }
        });
        Run("Ryzen SMU 参数", Smu);
        Run("键盘渐变", () =>
        {
            if (bridge.Config.App.BootKeyboardGradient)
                LogResult("键盘渐变", bridge.KeyboardGradient.Start());
        });
    }

    private static void Run(string name, Action action)
    {
        try
        {
            action();
        }
        catch (Exception ex)
        {
            Logger.Error($"开机应用 {name} 异常", ex);
        }
    }

    private static void LogResult(string name, CommandResult? res)
    {
        if (res == null)
            Logger.Info($"开机应用 {name}: 跳过");
        else if (!res.Success)
            Logger.Warn($"开机应用 {name} 失败: {res.Message}");
    }

    private static void Smu()
    {
        var smu = Bridge.Instance.Config.Smu;
        var controller = Bridge.Instance.RyzenSmu;
        foreach (var key in smu.BootApplyItems)
        {
            CommandResult? res = key switch
            {
                "StapmLimit" when smu.StapmLimit > 0 => controller.SetStapmLimit(smu.StapmLimit),
                "StapmTime" when smu.StapmTime > 0 => controller.SetStapmTime((uint)smu.StapmTime),
                "FastLimit" when smu.FastLimit > 0 => controller.SetFastLimit(smu.FastLimit),
                "SlowLimit" when smu.SlowLimit > 0 => controller.SetSlowLimit(smu.SlowLimit),
                "SlowTime" when smu.SlowTime > 0 => controller.SetSlowTime((uint)smu.SlowTime),
                "PptLimitRsmu" when smu.PptLimitRsmu > 0 => controller.SetPptLimitRsmu(smu.PptLimitRsmu),
                "VrmCurrentMp1" when smu.VrmCurrentMp1 > 0 => controller.SetVrmCurrentMp1((uint)smu.VrmCurrentMp1),
                "VrmCurrentRsmu" when smu.VrmCurrentRsmu > 0 => controller.SetVrmCurrentRsmu((uint)smu.VrmCurrentRsmu),
                "EdcLimitMp1" when smu.EdcLimitMp1 > 0 => controller.SetEdcLimitMp1((uint)smu.EdcLimitMp1),
                "EdcLimitRsmu" when smu.EdcLimitRsmu > 0 => controller.SetEdcLimitRsmu((uint)smu.EdcLimitRsmu),
                "TempLimitMp1" when smu.TempLimitMp1 > 0 => controller.SetTempLimitMp1((uint)smu.TempLimitMp1),
                "TempLimitRsmu" when smu.TempLimitRsmu > 0 => controller.SetTempLimitRsmu((uint)smu.TempLimitRsmu),
                "PboScalar" when smu.PboScalar > 0 => controller.SetPboScalar((uint)smu.PboScalar),
                "OcClk" when smu.OcClk != 0 => controller.SetOcClk(smu.OcClk),
                "OcVolt" when smu.OcVolt > 0 => controller.SetOcVolt((uint)smu.OcVolt),
                _ => null,
            };
            if (res == null)
                Logger.Info($"开机应用 SMU {key}: 跳过 (值为 0 或字段不存在)");
            else if (!res.Success)
                Logger.Warn($"开机应用 SMU {key} 失败: {res.Message}");
        }
    }

    private static void CPU()
    {
        var bridge = Bridge.Instance;
        var cpu = bridge.Config.Cpu.Active;
        LogResult("CPU 长时功耗", bridge.CPU.SetCpuLongPower(cpu.CpuLongPower));
        LogResult("CPU 短时功耗", bridge.CPU.SetCpuShortPower(cpu.CpuShortPower));
        LogResult("CPU 温度墙", bridge.CPU.SetCPUTempWall(cpu.CpuTempWall));
        LogResult("CPU 最大频率", bridge.Power.SetCPUMaxFrequency(cpu.CpuMaxFrequency));
        LogResult("CPU 睿频", cpu.CpuTurbo ? bridge.Power.EnableTurbo() : bridge.Power.DisableTurbo());
    }

    private static void GPU()
    {
        var bridge = Bridge.Instance;
        var gpu = bridge.Config.Gpu;
        if (bridge.Config.App.BootGpuUseAdvancedOffsets)
        {
            // 高级超频: 应用已保存的核心/显存频率偏移 (内部自含清零+读回验证+失败回滚,
            // 电源状态过渡期曲线读取失败等场景由其返回失败结果, 不抛出不阻塞其它自启项); 均为 0 时无需写入
            if (gpu.CoreClockOffsetMhz != 0 || gpu.MemoryClockOffsetMhz != 0)
                LogResult("GPU 频率偏移", bridge.NvidiaGpu.SetGpuOffsets(gpu.CoreClockOffsetMhz, gpu.MemoryClockOffsetMhz));
        }
        else
        {
            LogResult("GPU 核心最低频率", bridge.NvidiaGpu.LockGpuClock(gpu.GpuClock));
            LogResult("GPU 显存最低频率", bridge.NvidiaGpu.LockMemoryClock(gpu.MemoryClock));
        }
    }
}
