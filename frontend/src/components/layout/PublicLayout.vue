<script setup lang="ts">
import { ref } from 'vue'
import PublicHeader from '@/components/layout/PublicHeader.vue'
import PublicFooter from '@/components/layout/PublicFooter.vue'
import { useSmoothMotion } from '@/composables/useSmoothMotion'

const root = ref<HTMLElement | null>(null)
useSmoothMotion(root)
</script>

<template>
  <div ref="root" class="flex min-h-screen flex-col bg-paper text-ink">
    <PublicHeader />
    <main class="flex-1 pt-24">
      <RouterView />
    </main>
    <PublicFooter />
  </div>
</template>
