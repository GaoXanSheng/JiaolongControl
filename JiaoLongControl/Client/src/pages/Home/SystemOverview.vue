<script lang="ts" setup>
import imgCPU from '@/assets/icon/iconCPU.png'
import imgGPU from '@/assets/icon/gpu2.png'

defineProps<{
  cpuName: string
  gpuName: string
  memory: string
  os: string
}>()
</script>

<template>
  <div class="col-span-4 glass-card p-6 flex flex-col">
    <h2 class="text-[15px] font-medium text-ink/90 mb-4">系统概览</h2>
    <div class="flex-1 flex flex-col justify-between">
      <div class="flex items-center gap-4">
        <div class="badge-blue w-8 h-8 rounded-full flex items-center justify-center text-blue-500">
          <span
            :style="{ WebkitMaskImage: `url(${imgCPU})`, maskImage: `url(${imgCPU})` }"
            class="icon-mask icon-tint-blue w-4 h-4"
          ></span>
        </div>
        <div>
          <div class="text-xs text-ink/90">CPU</div>
          <div class="text-xs text-gray-500 mt-0.5">{{ cpuName }}</div>
        </div>
      </div>
      <div class="flex items-center gap-4">
        <div class="badge-green w-8 h-8 rounded-full flex items-center justify-center text-green-500">
          <span
            :style="{ WebkitMaskImage: `url(${imgGPU})`, maskImage: `url(${imgGPU})` }"
            class="icon-mask icon-tint-green w-4 h-4"
          ></span>
        </div>
        <div>
          <div class="text-xs text-ink/90">GPU</div>
          <div class="text-xs text-gray-500 mt-0.5">{{ gpuName }}</div>
        </div>
      </div>
      <div class="flex items-center gap-4">
        <div class="badge-yellow w-8 h-8 rounded-full flex items-center justify-center text-yellow-500">
          <icon-storage />
        </div>
        <div>
          <div class="text-xs text-ink/90">内存</div>
          <div class="text-xs text-gray-500 mt-0.5">{{ memory }}</div>
        </div>
      </div>
      <div class="flex items-center gap-4">
        <div class="badge-red w-8 h-8 rounded-full flex items-center justify-center text-red-500">
          <icon-computer />
        </div>
        <div>
          <div class="text-xs text-ink/90">系统</div>
          <div class="text-xs text-gray-500 mt-0.5">{{ os }}</div>
        </div>
      </div>
    </div>
  </div>
</template>
