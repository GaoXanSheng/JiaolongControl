<script setup lang="ts">
import {computed, onMounted, ref} from 'vue'
import {PerformanceMode, SystemInfo, SystemPerMode} from '@/utils/bridge'
import {useSystemInfoStore} from '@/stores/systemInfo'
import {timing} from '@/utils/timing'
import {storeToRefs} from 'pinia'
import {Message} from '@arco-design/web-vue'
import iconQuiet from '@/assets/icon/iconQuiet.png'
import iconBalanced from '@/assets/icon/iconBalanced.png'
import iconPerformance from '@/assets/icon/iconPerformance.png'
import PerformanceModeComp from './Home/PerformanceMode.vue'
import CoreMonitoringComp from './Home/CoreMonitoring.vue'
import WelcomeBannerComp from './Home/WelcomeBanner.vue'
import SystemOverviewComp from './Home/SystemOverview.vue'
import FanNoiseComp from './Home/FanNoise.vue'
import TemperatureChartComp from './Home/TemperatureChart.vue'

const systemInfoStore = useSystemInfoStore()
const {cpuTemp, gpuTemp, fanSpeed} = storeToRefs(systemInfoStore)

const performanceModes = ref([
  {id: SystemPerMode.PerformanceMode, name: '高性能', icon: iconPerformance, active: false},
  {id: SystemPerMode.BalanceMode, name: '平衡', icon: iconBalanced, active: false},
  {id: SystemPerMode.QuietMode, name: '静音', icon: iconQuiet, active: false},
])

const activeMode = computed(
  () => performanceModes.value.find((m) => m.active) || {name: '高性能', icon: iconPerformance},
)

async function fetchPerformanceMode() {
  try {
    const res = await PerformanceMode.Get()
    if (res.Success) {
      performanceModes.value.forEach((e) => {
        e.active = e.id === res.Data
      })
    }
  } catch (e) {
    console.error(e)
  }
}

async function setMode(id: SystemPerMode) {
  const previous = performanceModes.value.map((m) => m.active)
  performanceModes.value.forEach((m) => {
    m.active = m.id === id
  })
  try {
    const res = await PerformanceMode.Set(id)
    if (!res.Success) {
      performanceModes.value.forEach((m, i) => {
        m.active = previous[i] ?? false
      })
      Message.error(res.Message || '性能模式切换失败')
    }
  } catch {
    performanceModes.value.forEach((m, i) => {
      m.active = previous[i] ?? false
    })
    Message.error('性能模式切换失败')
  }
}

const cpuUsage = computed(() => systemInfoStore.cpuStats?.Usage ?? 0)
const gpuUsage = computed(() => systemInfoStore.gpuUtilization)
const maxFanRpm = computed(() => Math.max(fanSpeed.value.CPUFanSpeed, fanSpeed.value.GPUFanSpeed))

// 无噪音传感器: 以风扇转速查表估算 (标定: 3000 RPM≈25 dBA, 4800 RPM≈40 dBA)
const NOISE_CALIBRATION: Array<[rpm: number, dba: number]> = [
  [1500, 19],
  [3000, 25],
  [4800, 40],
  [5800, 45],
  [6800, 48],
]
const noiseLevel = computed(() => {
  const rpm = maxFanRpm.value
  const pts = NOISE_CALIBRATION
  if (rpm <= pts[0]![0]) return pts[0]![1]
  for (let i = 1; i < pts.length; i++) {
    const [hiRpm, hiDba] = pts[i]!
    if (rpm <= hiRpm) {
      const [loRpm, loDba] = pts[i - 1]!
      return Math.round(loDba + ((rpm - loRpm) / (hiRpm - loRpm)) * (hiDba - loDba))
    }
  }
  return pts[pts.length - 1]![1]
})

const sysCpuName = ref('Loading...')
const sysGpuName = ref('Loading...')
const sysMemory = ref('Loading...')
const sysOs = ref('Loading...')

async function fetchStaticInfo() {
  try {
    const res = await SystemInfo.GetSystemOverview()
    if (res.Success && res.Data) {
      sysCpuName.value = res.Data.CpuName
      sysGpuName.value = res.Data.GpuName
      sysMemory.value = res.Data.MemoryInfo
      sysOs.value = res.Data.OsVersion
    }
  } catch (e) {
    console.error('Failed to fetch system info', e)
  }
}

onMounted(() => {
  timing('Home onMounted')
  fetchStaticInfo()
  fetchPerformanceMode()
})
</script>

<template>
  <div class="p-6 h-full overflow-y-auto space-y-6 text-ink no-scrollbar">
    <!-- Row 1: 顶部 Banner -->
    <WelcomeBannerComp
      :active-mode-icon="activeMode.icon"
      :active-mode-name="activeMode.name"
      :cpu-temp="cpuTemp"
      :gpu-temp="gpuTemp"
    />

    <!-- Row 2: 模式 & 监控 -->
    <div class="grid grid-cols-12 gap-3 h-[250px]">
      <PerformanceModeComp :modes="performanceModes" @change-mode="setMode" />
      <CoreMonitoringComp
        :cpu-temp="cpuTemp"
        :cpu-usage="cpuUsage"
        :gpu-temp="gpuTemp"
        :gpu-usage="gpuUsage"
      />
    </div>

    <!-- Row 3: 系统概览 & 风扇 & 曲线 -->
    <div class="grid grid-cols-12 gap-6 h-[280px]">
      <SystemOverviewComp
        :cpu-name="sysCpuName"
        :gpu-name="sysGpuName"
        :memory="sysMemory"
        :os="sysOs"
      />
      <FanNoiseComp :noise-level="noiseLevel" :rpm="maxFanRpm" />
      <TemperatureChartComp :cpu-temp="cpuTemp" :gpu-temp="gpuTemp" />
    </div>
  </div>
</template>
