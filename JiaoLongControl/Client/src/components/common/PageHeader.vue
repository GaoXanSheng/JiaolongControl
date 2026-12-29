<script lang="ts" setup>
defineProps<{
  title: string
  subtitle?: string
}>()
</script>

<template>
  <div>
    <h1 class="text-2xl font-bold tracking-wide">{{ title }}</h1>
    <p v-if="subtitle" class="text-[13px] text-gray-500 mt-1">{{ subtitle }}</p>
  </div>
</template>
