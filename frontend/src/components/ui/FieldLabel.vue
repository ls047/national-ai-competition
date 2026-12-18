<script setup lang="ts">
defineProps<{
  label: string
}>()
</script>

<template>
  <label class="block">
    <span class="mb-2 block text-sm font-medium text-ink-soft">
      {{ label }}
    </span>
    <slot />
  </label>
</template>
