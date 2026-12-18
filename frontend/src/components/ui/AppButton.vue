<script setup lang="ts">
import { computed } from 'vue'

const props = withDefaults(
  defineProps<{
    to?: string
    type?: 'button' | 'submit'
    tone?: 'pine' | 'ink' | 'sheet' | 'clay'
    disabled?: boolean
  }>(),
  { type: 'button', tone: 'pine', disabled: false },
)

const classes = computed(() => {
  const tones = {
    pine: 'bg-pine text-paper hover:bg-pine-deep',
    ink: 'bg-ink text-paper hover:bg-pine-deep',
    sheet: 'bg-sheet text-ink hover:bg-moss',
    clay: 'bg-clay text-paper hover:bg-ink',
  }
  const disabled = props.disabled ? 'cursor-not-allowed opacity-60' : ''
  return `inline-flex items-center justify-center rounded-full px-5 py-3 text-sm font-medium transition duration-300 ease-out hover:-translate-y-0.5 ${tones[props.tone]} ${disabled}`
})
</script>

<template>
  <RouterLink v-if="to" :to="to" :class="classes">
    <slot />
  </RouterLink>
  <button v-else :type="type" :class="classes" :disabled="disabled">
    <slot />
  </button>
</template>
