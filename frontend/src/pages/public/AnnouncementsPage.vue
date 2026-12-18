<script setup lang="ts">
import PageIntro from '@/components/ui/PageIntro.vue'
</script>

<template>
  <PageIntro
    kicker="الإعلانات"
    title="لم يُنشر شيء بعد."
    text="مواعيد المسابقة وتغيير المهل والإشعارات العامة تظهر في هذه القائمة."
  />
  <div class="px-5 py-16 md:px-8">
    <div class="rounded-[2rem] border border-dashed border-line bg-sheet px-6 py-12" data-reveal>
      <p class="font-display text-3xl">اللوحة فارغة.</p>
      <p class="mt-3 max-w-md text-ink-soft">حين تنشر الإدارة إعلانًا، يظهر هنا مؤرّخًا.</p>
    </div>
  </div>
</template>
