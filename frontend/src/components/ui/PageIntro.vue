<script setup lang="ts">
import DrawLine from '@/components/motion/DrawLine.vue'

defineProps<{
  kicker: string
  title: string
  text?: string
}>()
</script>

<template>
  <header class="px-5 py-12 md:px-8 md:py-16" data-reveal>
    <p class="text-sm text-clay">{{ kicker }}</p>
    <h1 class="mt-3 max-w-3xl text-4xl md:text-5xl">{{ title }}</h1>
    <DrawLine class="mt-4 text-clay" />
    <p v-if="text" class="mt-4 max-w-2xl text-lg leading-8 text-ink-soft">{{ text }}</p>
  </header>
</template>
