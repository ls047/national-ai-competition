<script setup lang="ts">
import DrawLine from '@/components/motion/DrawLine.vue'

const stages = [
  { index: '٠١', title: 'التسجيل', text: 'أنشئ حسابًا، وكوّن فريقًا، وسجّل المحافظة والمؤسسة.' },
  { index: '٠٢', title: 'التسليم', text: 'صف المشروع، واختر المسار، وارفع الوثائق والفيديو والمصدر.' },
  { index: '٠٣', title: 'الفحص', text: 'تتحقق اللجنة الفنية من الاكتمال ومن تقرير التحليل التجريبي.' },
  { index: '٠٤', title: 'التحكيم', text: 'يقيّم المحكّمون رمز المشروع دون معرفة أصحابه، ويُنشر الترتيب بعد الاعتماد.' },
]
</script>

<template>
  <section class="px-4 py-12 md:px-6 md:py-16">
    <div data-reveal>
      <p class="text-sm text-ink-soft">مسار المشروع</p>
      <h2 class="mt-3 max-w-xl text-4xl">أربع خطوات من التسجيل إلى الترتيب.</h2>
      <DrawLine class="mt-4 text-clay" />
    </div>
    <ol class="mt-8 grid gap-3 md:grid-cols-4">
      <li v-for="stage in stages" :key="stage.index" class="rounded-[1.75rem] bg-sheet p-5" data-reveal>
        <span class="font-display text-3xl text-clay">{{ stage.index }}</span>
        <h3 class="mt-4 text-2xl">{{ stage.title }}</h3>
        <p class="mt-3 text-sm leading-7 text-ink-soft">{{ stage.text }}</p>
      </li>
    </ol>
  </section>
</template>
