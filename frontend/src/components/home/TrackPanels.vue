<template>
  <section class="grid gap-4 px-4 py-4 md:grid-cols-2 md:px-6 md:py-6">
    <RouterLink
      to="/tracks"
      class="group rounded-[2rem] bg-sheet px-6 py-10 transition duration-500 ease-out hover:-translate-y-1 md:px-8"
      data-reveal
    >
      <p class="text-sm text-clay">٠١ · البرمجيات</p>
      <h2 class="mt-4 text-4xl">تطبيقات ونماذج</h2>
      <p class="mt-4 max-w-md text-ink-soft">
        تعلم الآلة، والرؤية الحاسوبية، وأنظمة اللغة، وتحليل البيانات، والبرمجيات المدعومة بالذكاء الاصطناعي.
      </p>
      <span class="mt-8 inline-block text-sm underline decoration-clay underline-offset-4 transition-colors group-hover:text-clay">
        افتح مسار البرمجيات
      </span>
    </RouterLink>

    <RouterLink
      to="/tracks"
      class="group rounded-[2rem] bg-moss px-6 py-10 transition duration-500 ease-out hover:-translate-y-1 md:px-8"
      data-reveal
    >
      <p class="text-sm text-pine">٠٢ · الأجهزة</p>
      <h2 class="mt-4 text-4xl">آلات وأجهزة</h2>
      <p class="mt-4 max-w-md text-ink-soft">
        الروبوتات، والأنظمة المدمجة، والأجهزة الذكية، والأنظمة المادية التي يقودها الذكاء الاصطناعي.
      </p>
      <span class="mt-8 inline-block text-sm underline decoration-pine underline-offset-4 transition-colors group-hover:text-pine">
        افتح مسار الأجهزة
      </span>
    </RouterLink>
  </section>
</template>
