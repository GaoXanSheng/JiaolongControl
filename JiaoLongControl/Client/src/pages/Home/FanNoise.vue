<script lang="ts" setup>
import {computed, onMounted, onUnmounted, ref} from 'vue'
import imgFan from '@/assets/icon/iconFan.png'

defineProps<{
  rpm: number
  noiseLevel: number
}>()

// 模拟心电图 (ECG) 数据与生成逻辑
const ecgData = ref<number[]>(Array(50).fill(30))
let ecgIndex = 0
const ecgPattern = [0, 0, 0, 0, -2, 2, -25, 12, -2, -6, 0, 0, 0, 0, 0, 0]
let ecgTimer: ReturnType<typeof setInterval> | null = null

function tickEcg() {
  const offset = ecgPattern[ecgIndex] ?? 0
  ecgIndex = (ecgIndex + 1) % ecgPattern.length
  const noise = (Math.random() - 0.5) * 1.5
  ecgData.value.push(30 + offset + noise)
  if (ecgData.value.length > 50) ecgData.value.shift()
}

const ecgPointsString = computed(() =>
  ecgData.value
    .map((y, i) => {
      const x = (i / (ecgData.value.length - 1)) * 300
      return `${x.toFixed(1)},${y.toFixed(1)}`
    })
    .join(' '),
)

function startEcg() {
  stopEcg()
  ecgTimer = setInterval(tickEcg, 100)
}

function stopEcg() {
  if (ecgTimer) {
    clearInterval(ecgTimer)
    ecgTimer = null
  }
}

function onVisibilityChange() {
  if (document.hidden) stopEcg()
  else startEcg()
}

onMounted(() => {
  startEcg()
  document.addEventListener('visibilitychange', onVisibilityChange)
})

onUnmounted(() => {
  stopEcg()
  document.removeEventListener('visibilitychange', onVisibilityChange)
})
</script>

<template>
  <div class="col-span-4 glass-card p-6 flex flex-col">
    <h2 class="text-[15px] font-medium text-ink/90 mb-4">风扇与噪音</h2>

    <div class="flex items-center gap-4 mb-6">
      <div class="badge-neutral w-12 h-12 rounded-full flex items-center justify-center overflow-hidden">
        <span
          :style="{ WebkitMaskImage: `url(${imgFan})`, maskImage: `url(${imgFan})` }"
          class="icon-mask icon-tint-blue-bright w-7 h-7 animate-spin"
          style="animation-duration: 3s"
        ></span>
      </div>
      <div>
        <div class="flex items-baseline gap-1">
          <span class="text-3xl font-semibold">{{ rpm }}</span>
          <span class="text-xs text-gray-400">RPM</span>
        </div>
        <div class="text-xs text-gray-500">风扇转速</div>
      </div>
    </div>

    <!-- 模拟心电图 (ECG) -->
    <div class="h-16 flex items-center justify-center mb-6 overflow-hidden">
      <svg class="w-full h-full" preserveAspectRatio="none" viewBox="0 0 300 60">
        <defs>
          <linearGradient id="ecgGrad" x1="0%" x2="100%" y1="0%" y2="0%">
            <stop offset="0%" stop-color="#8A2BE2" stop-opacity="0.3" />
            <stop offset="50%" stop-color="#3B82F6" stop-opacity="0.8" />
            <stop offset="100%" stop-color="#10B981" stop-opacity="1" />
          </linearGradient>
          <filter id="glow" height="140%" width="140%" x="-20%" y="-20%">
            <feGaussianBlur result="blur" stdDeviation="1.2" />
            <feMerge>
              <feMergeNode in="blur" />
              <feMergeNode in="SourceGraphic" />
            </feMerge>
          </filter>
        </defs>
        <polyline
          :points="ecgPointsString"
          fill="none"
          filter="url(#glow)"
          stroke="url(#ecgGrad)"
          stroke-linecap="round"
          stroke-linejoin="round"
          stroke-width="2"
        />
      </svg>
    </div>

    <div class="mt-auto">
      <div class="flex items-baseline gap-1">
        <span class="text-2xl font-semibold">{{ noiseLevel }}</span>
        <span class="text-xs text-gray-400">dBA</span>
      </div>
      <div class="text-xs text-gray-500">当前噪音 (估算)</div>
    </div>
  </div>
</template>
