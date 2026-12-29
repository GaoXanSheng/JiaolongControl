<script lang="ts" setup>
import EditableValue from '@/components/common/EditableValue.vue'

withDefaults(
  defineProps<{
    label: string
    modelValue: number
    min?: number
    max?: number
    step?: number
    unit?: string
    signed?: boolean
    disabled?: boolean
    scale?: number
    precision?: number
    sliderClass?: string
    rowClass?: string
    labelRowClass?: string
    labelClass?: string
    valueClass?: string
    valueWrapClass?: string
    hint?: string
    note?: string
  }>(),
  {
    min: 0,
    max: 100,
    step: 1,
    unit: '',
    signed: false,
    disabled: false,
    scale: 1,
    precision: 0,
    sliderClass: 'w-full',
    rowClass: 'space-y-2',
    labelRowClass: 'flex justify-between items-center text-xs',
    labelClass: 'text-gray-300 flex items-center gap-1',
    valueClass: 'text-purple-400 font-medium font-mono',
    valueWrapClass: '',
    hint: undefined,
    note: undefined,
  },
)

const emit = defineEmits<{
  (e: 'update:modelValue', value: number): void
  (e: 'commit', value: number): void
  (e: 'change', value: number): void
}>()

function onSliderUpdate(value: number | number[]) {
  if (typeof value === 'number') emit('update:modelValue', value)
}

function onSliderChange(value: number | number[]) {
  if (typeof value === 'number') emit('change', value)
}
</script>

<template>
  <div :class="rowClass">
    <div :class="labelRowClass">
      <span :class="labelClass">
        <slot name="label">{{ label }}</slot>
        <span
          v-if="hint !== undefined"
          :title="hint || undefined"
          class="text-gray-500 cursor-pointer text-[10px] hover:text-gray-300"
          >ⓘ</span
        >
      </span>
      <span :class="valueWrapClass">
        <slot name="value">
          <EditableValue
            :class="valueClass"
            :disabled="disabled"
            :max="max"
            :min="min"
            :model-value="modelValue"
            :precision="precision"
            :scale="scale"
            :signed="signed"
            :step="step"
            :unit="unit"
            @commit="emit('commit', $event)"
            @update:model-value="emit('update:modelValue', $event)"
          />
        </slot>
      </span>
    </div>

    <div v-if="$slots.actions" class="flex items-center gap-4">
      <a-slider
        :class="[sliderClass, 'flex-1']"
        :disabled="disabled"
        :max="max"
        :min="min"
        :model-value="modelValue"
        :step="step"
        @change="onSliderChange"
        @update:model-value="onSliderUpdate"
      />
      <slot name="actions" />
    </div>
    <a-slider
      v-else
      :class="sliderClass"
      :disabled="disabled"
      :max="max"
      :min="min"
      :model-value="modelValue"
      :step="step"
      @change="onSliderChange"
      @update:model-value="onSliderUpdate"
    />

    <p v-if="note" class="text-[10px] text-gray-600 leading-relaxed whitespace-pre-line">
      {{ note }}
    </p>
    <slot name="extra" />
  </div>
</template>
