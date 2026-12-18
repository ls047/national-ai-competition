<script setup lang="ts">
import { computed } from 'vue'
import { useRoute } from 'vue-router'
import PageIntro from '@/components/ui/PageIntro.vue'

const route = useRoute()

const filters = [
  { to: '/results', label: 'الكل' },
  { to: '/results/software', label: 'البرمجيات' },
  { to: '/results/hardware', label: 'الأجهزة' },
]

const heading = computed(() => {
  if (route.name === 'SoftwareResults') return 'ترتيب البرمجيات'
  if (route.name === 'HardwareResults') return 'ترتيب الأجهزة'
  if (route.name === 'ResultProject') return `مشروع ${route.params.code}`
  return 'الترتيب المنشور'
})
</script>

<template>
  <PageIntro
    kicker="النتائج"
    :title="heading"
    text="يبقى الترتيب مخفيًا حتى تعتمده إدارة مخوّلة وتنشره."
  />
  <div class="flex gap-2 px-5 md:px-8">
    <RouterLink
      v-for="filter in filters"
      :key="filter.to"
      :to="filter.to"
      class="rounded-full px-4 py-2 text-sm transition duration-300"
      :class="route.path === filter.to ? 'bg-ink text-paper' : 'bg-sheet text-ink'"
    >
      {{ filter.label }}
    </RouterLink>
  </div>
  <div class="px-5 py-8 md:px-8">
    <div class="grid grid-cols-[80px_1fr_140px] overflow-hidden rounded-t-[1.5rem] bg-sheet text-sm">
      <span class="border-e border-line px-3 py-3">الترتيب</span>
      <span class="border-e border-line px-3 py-3">المشروع</span>
      <span class="px-3 py-3">الدرجة</span>
    </div>
    <p class="rounded-b-[1.5rem] bg-sheet px-4 py-10 text-ink-soft">
      لا صفوف منشورة في هذا العرض.
    </p>
  </div>
</template>
