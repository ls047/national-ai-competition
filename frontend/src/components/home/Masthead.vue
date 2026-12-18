<script setup lang="ts">
import AppButton from '@/components/ui/AppButton.vue'
import ColorGrid from '@/components/motion/ColorGrid.vue'
import DrawLine from '@/components/motion/DrawLine.vue'
</script>

<template>
  <section id="hero" class="-mt-24 overflow-hidden rounded-b-[2.75rem] bg-pine-deep text-paper lg:grid lg:grid-cols-[1.35fr_0.85fr]">
    <div class="px-5 pt-36 pb-12 md:px-8 md:pt-40 md:pb-16" data-reveal>
      <p class="text-sm text-moss">المنصة الوطنية للمسابقة</p>
      <h1 class="mt-5 max-w-3xl text-4xl leading-[1.8] md:text-6xl">
        من هنا تسجّل الفرق، وتسلّم مشاريعها، وتُحكَّم.
      </h1>
      <DrawLine class="mt-6 text-moss" />
      <p class="mt-4 max-w-xl text-lg leading-9 text-moss">
        مكان واحد لفرق المحافظات، وملفات المشاريع، والفحص الفني، والترتيب في المسارين.
      </p>
      <div class="mt-8 flex flex-wrap gap-3">
        <AppButton to="/register" tone="sheet">سجّل فريقًا</AppButton>
        <AppButton to="/tracks" tone="clay">اعرض المسارين</AppButton>
      </div>
    </div>

    <div class="px-5 pb-10 md:px-8 lg:py-36">
      <ColorGrid />
    </div>
  </section>
</template>
