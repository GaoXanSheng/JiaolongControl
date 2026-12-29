import type {SmuSectionType} from '@/types/config'

// CONFIG_GROUPS 走 Set+key 的动态应用，仅允许数值型 Smu 字段（数组字段如 CurveOptimizerPerCore 不适用）
export type NumericSmuKey = {
  [K in keyof SmuSectionType]: SmuSectionType[K] extends number ? K : never
}[keyof SmuSectionType]

export interface ConfigGroupItem {
  label: string
  key: NumericSmuKey
  min: number
  max: number
  step?: number
  unit: string
  sliderClass: string
}

export interface ConfigGroup {
  title: string
  items: ConfigGroupItem[]
}

export const CONFIG_GROUPS: ConfigGroup[] = [
  {
    title: '功耗限制 (Power Limits)',
    items: [
      {
        label: 'STAPM 长期功耗上限',
        key: 'StapmLimit',
        min: 0,
        max: 200,
        unit: 'W',
        sliderClass: 'slider-purple',
      },
      {
        label: 'STAPM 时间窗口',
        key: 'StapmTime',
        min: 0,
        max: 3600,
        unit: 's',
        sliderClass: 'slider-purple',
      },
      {
        label: 'Fast 瞬时功耗上限',
        key: 'FastLimit',
        min: 0,
        max: 200,
        unit: 'W',
        sliderClass: 'slider-purple',
      },
      {
        label: 'Slow 持续功耗上限',
        key: 'SlowLimit',
        min: 0,
        max: 200,
        unit: 'W',
        sliderClass: 'slider-purple',
      },
      {
        label: 'Slow 功耗时间窗口',
        key: 'SlowTime',
        min: 0,
        max: 3600,
        unit: 's',
        sliderClass: 'slider-purple',
      },
      {
        label: 'PPT 功耗限制 (RSMU)',
        key: 'PptLimitRsmu',
        min: 0,
        max: 200,
        unit: 'W',
        sliderClass: 'slider-purple',
      },
    ],
  },
  {
    title: '电流限制 (Current Limits)',
    items: [
      {
        label: 'VRM 持续电流限制 (MP1)',
        key: 'VrmCurrentMp1',
        min: 0,
        max: 300000,
        step: 1000,
        unit: 'mA',
        sliderClass: 'slider-blue',
      },
      {
        label: 'VRM 持续电流限制 (RSMU)',
        key: 'VrmCurrentRsmu',
        min: 0,
        max: 300000,
        step: 1000,
        unit: 'mA',
        sliderClass: 'slider-blue',
      },
      {
        label: 'EDC 瞬间电流限制 (MP1)',
        key: 'EdcLimitMp1',
        min: 0,
        max: 300000,
        step: 1000,
        unit: 'mA',
        sliderClass: 'slider-blue',
      },
      {
        label: 'EDC 瞬间电流限制 (RSMU)',
        key: 'EdcLimitRsmu',
        min: 0,
        max: 300000,
        step: 1000,
        unit: 'mA',
        sliderClass: 'slider-blue',
      },
    ],
  },
  {
    title: '温度控制 (Thermal Control)',
    items: [
      {
        label: '温度墙限制 (MP1)',
        key: 'TempLimitMp1',
        min: 40,
        max: 115,
        unit: '℃',
        sliderClass: 'slider-red',
      },
      {
        label: '温度墙限制 (RSMU)',
        key: 'TempLimitRsmu',
        min: 40,
        max: 115,
        unit: '℃',
        sliderClass: 'slider-red',
      },
    ],
  },
  {
    title: '时钟与超频 (Clocks & OC)',
    items: [
      {
        label: 'PBO 倍率上限选择',
        key: 'PboScalar',
        min: 1,
        max: 10,
        unit: 'x',
        sliderClass: 'slider-purple',
      },
      {
        label: '超频核心频率偏移',
        key: 'OcClk',
        min: -500,
        max: 500,
        step: 25,
        unit: 'MHz',
        sliderClass: 'slider-purple',
      },
      {
        label: '超频核心电压设定',
        key: 'OcVolt',
        min: 0,
        max: 1550,
        step: 5,
        unit: 'mV',
        sliderClass: 'slider-purple',
      },
    ],
  },
]
