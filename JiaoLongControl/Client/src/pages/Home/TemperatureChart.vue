<script lang="ts" setup>
import {computed, onMounted, onUnmounted, ref} from 'vue'
import VChart from 'vue-echarts'
import {use} from 'echarts/core'
import {CanvasRenderer} from 'echarts/renderers'
import {LineChart} from 'echarts/charts'
import {GridComponent, LegendComponent, TooltipComponent} from 'echarts/components'
import {chartTheme} from '@/theme/theme'

use([CanvasRenderer, LineChart, GridComponent, TooltipComponent, LegendComponent])

const props = defineProps<{
  cpuTemp: number
  gpuTemp: number
}>()

const TEMP_HISTORY_LEN = 10
const tempHistory = ref<{ cpu: number | null; gpu: number | null }[]>(
  Array.from({length: TEMP_HISTORY_LEN}, () => ({cpu: null, gpu: null})),
)
let historyTimer: ReturnType<typeof setInterval> | null = null

function startTimer() {
  stopTimer()
  historyTimer = setInterval(() => {
    tempHistory.value.push({cpu: props.cpuTemp, gpu: props.gpuTemp})
    if (tempHistory.value.length > TEMP_HISTORY_LEN) tempHistory.value.shift()
  }, 2000)
}

function stopTimer() {
  if (historyTimer) {
    clearInterval(historyTimer)
    historyTimer = null
  }
}

function onVisibilityChange() {
  if (document.hidden) stopTimer()
  else startTimer()
}

onMounted(() => {
  startTimer()
  document.addEventListener('visibilitychange', onVisibilityChange)
})

onUnmounted(() => {
  stopTimer()
  document.removeEventListener('visibilitychange', onVisibilityChange)
})

const lineChartOption = computed(() => ({
  grid: {top: 30, bottom: 20, left: 35, right: 10},
  legend: {
    data: ['CPU', 'GPU'],
    icon: 'roundRect',
    itemWidth: 12,
    itemHeight: 4,
    textStyle: {color: chartTheme.value.legend, fontSize: 10},
    top: 0,
  },
  xAxis: {
    type: 'category',
    data: Array(TEMP_HISTORY_LEN).fill(''),
    axisLine: {show: false},
    axisTick: {show: false},
    axisLabel: {color: chartTheme.value.axis, fontSize: 10, margin: 12},
  },
  yAxis: {
    type: 'value',
    min: 0,
    max: 100,
    interval: 25,
    splitLine: {lineStyle: {color: chartTheme.value.line}},
    axisLabel: {color: chartTheme.value.axis, fontSize: 10, formatter: '{value}°C'},
  },
  series: [
    {
      name: 'CPU',
      data: tempHistory.value.map((i) => i.cpu),
      type: 'line',
      smooth: true,
      symbol: 'circle',
      symbolSize: 6,
      lineStyle: {color: '#3B82F6', width: 3},
      itemStyle: {color: '#3B82F6'},
    },
    {
      name: 'GPU',
      data: tempHistory.value.map((i) => i.gpu),
      type: 'line',
      smooth: true,
      symbol: 'circle',
      symbolSize: 6,
      lineStyle: {color: '#10B981', width: 3},
      itemStyle: {color: '#10B981'},
    },
  ],
}))
</script>

<template>
  <div class="col-span-4 glass-card p-6 flex flex-col">
    <h2 class="text-[15px] font-medium text-ink/90 mb-2">温度曲线</h2>
    <div class="flex-1">
      <VChart :option="lineChartOption" autoresize />
    </div>
  </div>
</template>

<style scoped>
.echarts {
  width: 100%;
  height: 100%;
}
</style>
