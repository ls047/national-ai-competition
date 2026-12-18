<script setup lang="ts">
import { ref } from 'vue'
import { useRouter } from 'vue-router'
import { useAuthStore } from '@/stores/auth'
import { arabicError } from '@/api/errors'
import AppButton from '@/components/ui/AppButton.vue'
import FieldLabel from '@/components/ui/FieldLabel.vue'
import DrawLine from '@/components/motion/DrawLine.vue'

const auth = useAuthStore()
const router = useRouter()

const fullName = ref('')
const email = ref('')
const phoneNumber = ref('')
const password = ref('')
const message = ref('')
const pending = ref(false)

async function submit() {
  message.value = ''
  pending.value = true
  try {
    await auth.register({
      fullName: fullName.value,
      email: email.value,
      password: password.value,
      phoneNumber: phoneNumber.value || undefined,
    })
    await router.push('/participant/dashboard')
  } catch (error) {
    message.value = arabicError(error, 'تعذّر التسجيل.')
  } finally {
    pending.value = false
  }
}
</script>

<template>
  <section class="grid min-h-[70vh] lg:grid-cols-[1.1fr_0.9fr]">
    <form class="flex flex-col gap-5 px-5 py-12 md:px-8" @submit.prevent="submit">
      <p class="text-sm text-clay">مشارك</p>
      <h1 class="text-5xl">أنشئ حسابًا</h1>
      <DrawLine class="-mt-2 text-clay" />
      <FieldLabel label="الاسم الكامل">
        <input v-model="fullName" class="field-input" type="text" autocomplete="name" required />
      </FieldLabel>
      <FieldLabel label="البريد الإلكتروني">
        <input v-model="email" class="field-input" dir="ltr" type="email" autocomplete="email" required />
      </FieldLabel>
      <FieldLabel label="الهاتف">
        <input v-model="phoneNumber" class="field-input" dir="ltr" type="tel" autocomplete="tel" />
      </FieldLabel>
      <FieldLabel label="كلمة المرور">
        <input v-model="password" class="field-input" dir="ltr" type="password" autocomplete="new-password" minlength="8" required />
      </FieldLabel>
      <p v-if="message" class="rounded-2xl border border-clay bg-sheet px-3 py-3 text-sm">{{ message }}</p>
      <AppButton type="submit" :disabled="pending">{{ pending ? 'جارٍ إنشاء الحساب' : 'تسجيل' }}</AppButton>
      <RouterLink to="/login" class="text-sm text-ink-soft underline decoration-line underline-offset-4">
        لديك حساب؟ ادخل
      </RouterLink>
    </form>
    <aside class="m-4 rounded-[2rem] bg-moss px-6 py-12 md:px-8" data-reveal>
      <h2 class="text-3xl">بعد ذلك تبني الفريق.</h2>
      <ol class="mt-6 space-y-3 text-ink-soft">
        <li>١. سمِّ الفريق واختر المحافظة.</li>
        <li>٢. أضف بقية الأعضاء.</li>
        <li>٣. افتح مشروع برمجيات أو أجهزة.</li>
      </ol>
    </aside>
  </section>
</template>
