<script setup lang="ts">
import PageIntro from '@/components/ui/PageIntro.vue'
import ScoreTable from '@/components/home/ScoreTable.vue'

const rules = [
  { title: 'الحسابات', text: 'يسجّل المشارك ببريد إلكتروني. تُحفظ كلمات المرور مرمّزة فقط.' },
  { title: 'الفرق', text: 'للفريق اسم ووصف ومحافظة ومؤسسة وقائد وأعضاء. يدير القائد التسليم.' },
  { title: 'الملفات', text: 'تُحفظ الوثائق والفيديو وأرشيف المصدر خارج الموقع العام. يتبع التنزيل صلاحية المستخدم.' },
  { title: 'النسخ', text: 'يحتفظ كل تسليم برقم نسخة ووقت وبصمة للأرشيف.' },
  { title: 'إخفاء الهوية', text: 'يفتح المحكّم رمز المشروع. لا يرى أسماء المشاركين ولا بيانات التواصل ولا درجات المحكّمين الآخرين قبل الاعتماد.' },
]
</script>

<template>
  <PageIntro
    kicker="القواعد"
    title="ما يعتمد عليه كل فريق ومحكّم."
    text="هذه قواعد تشغيل المنصة في نسختها التجريبية."
  />
  <div class="grid gap-3 px-4 pb-4 md:px-6">
    <article v-for="rule in rules" :key="rule.title" class="grid gap-2 rounded-[1.75rem] bg-sheet px-5 py-6 md:grid-cols-[220px_1fr] md:px-8" data-reveal>
      <h2 class="font-display text-2xl">{{ rule.title }}</h2>
      <p class="text-ink-soft">{{ rule.text }}</p>
    </article>
  </div>
  <ScoreTable />
</template>
