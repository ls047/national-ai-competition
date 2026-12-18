<script setup lang="ts">
import { ref } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import { useAuthStore } from '@/stores/auth'
import { arabicError } from '@/api/errors'
import AppButton from '@/components/ui/AppButton.vue'
import FieldLabel from '@/components/ui/FieldLabel.vue'
import DrawLine from '@/components/motion/DrawLine.vue'

const auth = useAuthStore()
const route = useRoute()
const router = useRouter()

const email = ref('')
const password = ref('')
const message = ref('')
const pending = ref(false)

async function submit() {
  message.value = ''
  pending.value = true
  try {
    await auth.login({ email: email.value, password: password.value })
    const redirect = typeof route.query.redirect === 'string' ? route.query.redirect : '/'
    await router.push(redirect)
  } catch (error) {
    message.value = arabicError(error, 'تعذّر تسجيل الدخول.')
  } finally {
    pending.value = false
  }
}
</script>

<template>
  <section class="grid min-h-[70vh] lg:grid-cols-2">
    <form class="flex flex-col gap-5 px-5 py-12 md:px-8" @submit.prevent="submit">
      <p class="text-sm text-clay">الحساب</p>
      <h1 class="text-5xl">دخول</h1>
      <DrawLine class="-mt-2 text-clay" />
      <FieldLabel label="البريد الإلكتروني">
        <input v-model="email" class="field-input" dir="ltr" type="email" autocomplete="email" required />
      </FieldLabel>
      <FieldLabel label="كلمة المرور">
        <input v-model="password" class="field-input" dir="ltr" type="password" autocomplete="current-password" required />
      </FieldLabel>
      <p v-if="message" class="rounded-2xl border border-clay bg-sheet px-3 py-3 text-sm">{{ message }}</p>
      <AppButton type="submit" :disabled="pending">
        {{ pending ? 'جارٍ الدخول' : 'دخول' }}
      </AppButton>
      <RouterLink to="/register" class="text-sm text-ink-soft underline decoration-line underline-offset-4">
        ليس لديك حساب؟ سجّل
      </RouterLink>
    </form>
    <aside class="m-4 hidden rounded-[2rem] bg-pine-deep px-8 py-16 text-paper lg:block" data-reveal>
      <p class="font-display text-4xl">المشاركون والمحكّمون والإدارة يدخلون من الباب نفسه.</p>
      <p class="mt-4 text-moss">مساحة العمل التي تراها تعتمد على الدور المرتبط بالحساب.</p>
    </aside>
  </section>
</template>
