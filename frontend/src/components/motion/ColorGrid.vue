<script setup lang="ts">
const facts = [
  { tone: 'bg-moss text-ink', label: 'المساران', value: 'برمجيات وأجهزة' },
  { tone: 'bg-clay text-paper', label: 'الفرق', value: 'مشروع واحد' },
  { tone: 'bg-sheet text-ink', label: 'التحكيم', value: 'بلا هوية' },
  { tone: 'bg-pine text-paper', label: 'النتائج', value: 'بعد الاعتماد' },
]

const chips = ['bg-moss', 'bg-clay', 'bg-pine', 'bg-sheet']
</script>

<template>
  <div>
    <div class="grid grid-cols-2 gap-2.5">
      <div v-for="fact in facts" :key="fact.label" data-swatch class="min-h-28 rounded-3xl p-4" :class="fact.tone">
        <p class="text-xs">{{ fact.label }}</p>
        <p class="mt-2 font-display text-xl leading-snug">{{ fact.value }}</p>
      </div>
    </div>
    <div class="mt-2.5 grid grid-cols-4 gap-2.5">
      <div v-for="tone in chips" :key="tone" data-swatch class="h-14 rounded-2xl" :class="tone" />
    </div>
  </div>
</template>
