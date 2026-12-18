<script setup lang="ts">
import PageIntro from '@/components/ui/PageIntro.vue'

const software = [
  'تطبيقات الذكاء الاصطناعي',
  'نماذج تعلم الآلة',
  'تحليل البيانات',
  'الرؤية الحاسوبية',
  'معالجة اللغة الطبيعية',
  'أنظمة برمجية مدعومة بالذكاء الاصطناعي',
]

const hardware = ['الروبوتات', 'الأجهزة الذكية', 'الأنظمة المدمجة', 'أنظمة مادية مدعومة بالذكاء الاصطناعي']
</script>

<template>
  <PageIntro
    kicker="المسارات"
    title="مساران. تسليم واحد لكل فريق."
    text="يختار الفريق البرمجيات أو الأجهزة. يظهر الاختيار لاحقًا في رمز المشروع، مثل NAIC-SW-001 أو NAIC-HW-002."
  />
  <section class="grid gap-4 px-4 pb-8 md:grid-cols-2 md:px-6">
    <article id="software" class="rounded-[2rem] bg-sheet px-6 py-10 md:px-8" data-reveal>
      <h2 class="text-4xl">البرمجيات</h2>
      <ul class="mt-6">
        <li v-for="item in software" :key="item" class="border-t border-line py-3 first:border-t-0">{{ item }}</li>
      </ul>
    </article>
    <article id="hardware" class="rounded-[2rem] bg-moss px-6 py-10 md:px-8" data-reveal>
      <h2 class="text-4xl">الأجهزة</h2>
      <ul class="mt-6">
        <li v-for="item in hardware" :key="item" class="border-t border-pine/15 py-3 first:border-t-0">{{ item }}</li>
      </ul>
    </article>
  </section>
</template>
