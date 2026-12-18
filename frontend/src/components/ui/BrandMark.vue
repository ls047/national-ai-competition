<script setup lang="ts">
withDefaults(defineProps<{ light?: boolean }>(), { light: false })
</script>

<template>
  <span
    class="inline-grid size-9 shrink-0 place-items-center rounded-xl border font-display text-sm"
    :class="light ? 'border-moss bg-pine text-paper' : 'border-white/80 bg-paper text-pine shadow-sm'"
  >
    م
  </span>
</template>
