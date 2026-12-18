<script setup lang="ts">
import { computed } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import { useAuthStore } from '@/stores/auth'
import { adminNav, areaLabel, judgeNav, participantNav, reviewNav } from '@/navigation'
import BrandMark from '@/components/ui/BrandMark.vue'

const route = useRoute()
const router = useRouter()
const auth = useAuthStore()

function selected(to: string) {
  if (to === '/admin/projects' || to === '/judge/projects') return route.path.startsWith(to)
  return route.path === to
}

const links = computed(() => {
  if (route.meta.area === 'Participant') return participantNav
  if (route.meta.area === 'Judge') return judgeNav
  if (
    auth.user &&
    !auth.hasAnyRole(['SuperAdministrator', 'OrganizationAdministrator'])
  ) {
    return reviewNav
  }
  return adminNav
})

async function signOut() {
  await auth.logout()
  await router.push({ name: 'Login' })
}
</script>

<template>
  <div class="min-h-screen bg-paper text-ink md:grid md:grid-cols-[250px_1fr]">
    <aside class="flex flex-col border-b border-ink bg-pine-deep text-paper md:min-h-screen md:border-b-0 md:border-e">
      <RouterLink to="/" class="flex items-center gap-3 px-5 py-5">
        <BrandMark light />
        <span>
          <span class="block font-display text-xl leading-none">المسابقة الوطنية</span>
          <span class="mt-1 block text-sm text-moss">{{ areaLabel(route.meta.area) }}</span>
        </span>
      </RouterLink>

      <nav class="flex gap-2 overflow-x-auto px-3 pb-4 md:flex-col md:overflow-visible md:px-3">
        <RouterLink
          v-for="item in links"
          :key="item.to"
          :to="item.to"
          class="shrink-0 rounded-full px-3 py-2 text-sm transition duration-300 hover:bg-pine hover:text-paper"
          :class="selected(item.to) ? 'bg-clay text-paper' : 'text-moss'"
        >
          {{ item.label }}
        </RouterLink>
      </nav>

      <button
        class="mt-auto hidden border-t border-pine px-5 py-4 text-start text-sm text-moss hover:text-paper md:block"
        type="button"
        @click="signOut"
      >
        خروج
      </button>
    </aside>

    <div class="min-w-0">
      <div class="flex items-center justify-between border-b border-line px-5 py-4 md:px-8">
        <p class="text-sm text-ink-soft">مساحة {{ areaLabel(route.meta.area) }}</p>
        <button class="text-sm underline decoration-clay underline-offset-4 md:hidden" type="button" @click="signOut">
          خروج
        </button>
      </div>
      <div class="px-5 py-8 md:px-10 md:py-10">
        <RouterView />
      </div>
    </div>
  </div>
</template>
