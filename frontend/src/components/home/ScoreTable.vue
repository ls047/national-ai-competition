<script setup lang="ts">
import { criteria } from '@/navigation'
import DrawLine from '@/components/motion/DrawLine.vue'
</script>

<template>
  <section class="mx-4 mb-6 grid gap-8 rounded-[2rem] bg-sheet px-5 py-12 md:mx-6 md:grid-cols-[0.8fr_1.2fr] md:px-8" data-reveal>
    <div>
      <p class="text-sm text-ink-soft">التقييم</p>
      <h2 class="mt-3 text-4xl">مئة نقطة، وستة معايير.</h2>
      <DrawLine class="mt-4 text-pine" />
      <p class="mt-4 max-w-sm text-ink-soft">
        يقيّم كل محكّم باستقلال. تحسب المنصة متوسط المعايير وتُخفي الهويات.
      </p>
    </div>
    <div class="overflow-hidden rounded-[1.75rem]">
      <div
        v-for="item in criteria"
        :key="item.name"
        class="flex items-baseline justify-between gap-4 border-b border-line bg-paper px-4 py-4 last:border-b-0"
      >
        <span>{{ item.name }}</span>
        <span class="font-display text-2xl">{{ item.points }}</span>
      </div>
      <div class="flex items-baseline justify-between bg-ink px-4 py-4 text-paper">
        <span class="text-sm">المجموع</span>
        <span class="font-display text-3xl">100</span>
      </div>
    </div>
  </section>
</template>
