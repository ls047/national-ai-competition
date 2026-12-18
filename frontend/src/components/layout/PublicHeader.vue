<script setup lang="ts">
import { nextTick, onMounted, onUnmounted, ref, watch } from 'vue'
import { useRoute } from 'vue-router'
import { publicNav } from '@/navigation'
import BrandMark from '@/components/ui/BrandMark.vue'

const route = useRoute()
const open = ref(false)
const overDark = ref(route.path === '/')
let observer: IntersectionObserver | undefined

function selected(to: string) {
  if (to === '/results') return route.path.startsWith('/results')
  return route.path === to
}

function watchHero() {
  observer?.disconnect()
  const hero = route.path === '/' ? document.getElementById('hero') : null
  overDark.value = Boolean(hero)
  if (!hero) return
  observer = new IntersectionObserver(
    ([entry]) => {
      overDark.value = entry.isIntersecting
    },
    { rootMargin: '-72px 0px 0px 0px', threshold: 0 },
  )
  observer.observe(hero)
}

onMounted(() => nextTick(watchHero))
onUnmounted(() => observer?.disconnect())

watch(
  () => route.path,
  async () => {
    open.value = false
    await nextTick()
    watchHero()
  },
)
</script>

<template>
  <header class="fixed inset-x-0 top-0 z-30 flex justify-center px-3 pt-3 md:pt-4">
    <div class="w-full max-w-5xl">
      <div class="liquid-glass flex items-center justify-between gap-3 rounded-full px-3 py-2 md:px-4">
        <RouterLink to="/" class="flex items-center gap-3">
          <BrandMark />
          <span class="hidden leading-tight sm:block">
            <span class="block text-base leading-none" :class="overDark ? 'text-paper' : 'text-ink'">المسابقة الوطنية</span>
            <span class="mt-1 block text-xs" :class="overDark ? 'text-moss' : 'text-ink/75'">للذكاء الاصطناعي</span>
          </span>
        </RouterLink>

        <nav class="hidden items-center gap-1 md:flex">
          <RouterLink
            v-for="item in publicNav"
            :key="item.to"
            :to="item.to"
            class="rounded-full px-3 py-2 text-sm"
            :class="
              selected(item.to)
                ? overDark
                  ? 'bg-white/15 text-paper'
                  : 'bg-ink/8 text-ink'
                : overDark
                  ? 'text-paper hover:bg-white/10'
                  : 'text-ink hover:bg-ink/5'
            "
          >
            {{ item.label }}
          </RouterLink>
        </nav>

        <div class="hidden items-center gap-2 md:flex">
          <RouterLink
            to="/login"
            class="rounded-full px-3 py-2 text-sm"
            :class="overDark ? 'text-paper hover:bg-white/10' : 'text-ink hover:bg-ink/5'"
          >
            دخول
          </RouterLink>
          <RouterLink to="/register" class="rounded-full bg-ink px-4 py-2 text-sm text-paper">تسجيل</RouterLink>
        </div>

        <button
          class="rounded-full border px-3 py-2 text-sm md:hidden"
          :class="overDark ? 'border-white/40 bg-white/10 text-paper' : 'border-ink/15 bg-white/25 text-ink'"
          type="button"
          @click="open = !open"
        >
          {{ open ? 'إغلاق' : 'القائمة' }}
        </button>
      </div>

      <div
        v-if="open"
        class="liquid-glass mt-2 flex flex-col gap-3 rounded-[1.75rem] px-5 py-4 md:hidden"
        :class="overDark ? 'text-paper' : 'text-ink'"
      >
        <RouterLink v-for="item in publicNav" :key="item.to" :to="item.to" class="text-lg">
          {{ item.label }}
        </RouterLink>
        <RouterLink to="/login">دخول</RouterLink>
        <RouterLink to="/register" class="rounded-full bg-ink px-4 py-3 text-center text-paper">تسجيل</RouterLink>
      </div>
    </div>
  </header>
</template>
