<script setup lang="ts">
import PageIntro from '@/components/ui/PageIntro.vue'

const digits = ['١', '٢', '٣', '٤', '٥']

const objectives = [
  'جمع التسجيل والتسليم والإدارة في مكان واحد.',
  'توحيد معايير التقييم لكل الفرق.',
  'إخفاء هويات المشاركين عن المحكّمين.',
  'حفظ سجل لكل نسخة من التسليم.',
  'نشر الترتيب بعد اعتماد الإدارة فقط.',
]
</script>

<template>
  <PageIntro
    kicker="نظرة عامة"
    title="المسابقة تُدار من مكان واحد."
    text="تتبع المنصة الفريق من إنشاء الحساب حتى التأهل ونشر النتيجة."
  />
  <section class="grid gap-4 px-4 md:grid-cols-2 md:px-6">
    <article class="rounded-[2rem] bg-sheet px-6 py-10 md:px-8" data-reveal>
      <p class="text-sm text-ink-soft">التأهيل عن بُعد</p>
      <h2 class="mt-3 text-3xl">تسليم، ثم فحص، ثم تقييم.</h2>
      <p class="mt-4 text-ink-soft">
        ترفع الفرق الوثائق وفيديو العرض وأرشيف المصدر. يطلب المراجعون تصحيحًا أو يعتمدون المشروع للتحكيم.
      </p>
    </article>
    <article class="rounded-[2rem] bg-moss px-6 py-10 md:px-8" data-reveal>
      <p class="text-sm text-pine">النهائي الحضوري</p>
      <h2 class="mt-3 text-3xl">الفرق المتأهلة تعرض مشاريعها.</h2>
      <p class="mt-4 text-ink-soft">
        تبقى المرحلة النهائية في النظام نفسه: يُضاف الحضور والعرض والدرجات النهائية دون استبدال سجلات التأهيل.
      </p>
    </article>
  </section>
  <ol class="mx-4 my-8 overflow-hidden rounded-[2rem] bg-sheet md:mx-6">
    <li
      v-for="(objective, index) in objectives"
      :key="objective"
      class="flex gap-4 border-t border-line px-6 py-4 first:border-t-0"
    >
      <span class="font-display text-xl text-clay">{{ digits[index] }}</span>
      <span>{{ objective }}</span>
    </li>
  </ol>
</template>
