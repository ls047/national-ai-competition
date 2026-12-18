<script setup lang="ts">
import { computed } from 'vue'
import { useRoute } from 'vue-router'
import { areaLabel } from '@/navigation'

const route = useRoute()

const briefs: Record<string, string> = {
  ParticipantDashboard: 'وضع الفريق، ومهلة التسليم، وحالة الفحص، والإشعارات غير المقروءة.',
  ParticipantTeam: 'اسم الفريق، والمحافظة، والمؤسسة، وحالة التسجيل.',
  ParticipantMembers: 'أعضاء الفريق والدور الذي يحمله كل شخص.',
  ParticipantProject: 'العنوان، والمشكلة، والحل، والمسار، والتقنيات المستخدمة.',
  ParticipantSubmit: 'الوثائق، وفيديو العرض، وأرشيف المصدر، ورابط المستودع.',
  ParticipantStatus: 'مسودة، أو مسلَّم، أو قيد الفحص، أو بحاجة إلى تصحيح، أو متأهل.',
  ParticipantNotifications: 'تأكيدات التسجيل، وطلبات التصحيح، والنتائج المنشورة.',
  AdminDashboard: 'المشاركون، والفرق، والمساران، والمشاريع بانتظار الفحص.',
  AdminUsers: 'الحسابات، والأدوار، وإمكانية الدخول.',
  AdminTeams: 'الفرق المسجّلة والمحافظات التي جاءت منها.',
  AdminProjects: 'رموز المشاريع، والمسارات، وحالة كل تسليم.',
  AdminProject: 'الملفات، وملاحظات الفحص، وتقرير التحليل، وتغيير الحالة.',
  AdminReviews: 'اعتماد المشروع، أو رفضه، أو إعادته للتصحيح.',
  AdminJudges: 'حسابات المحكّمين وتخصصاتهم.',
  AdminAssignments: 'المشاريع المجهولة التي يقيّمها كل محكّم.',
  AdminResults: 'الترتيب المحسوب، ثم الاعتماد، ثم النشر.',
  CompetitionSettings: 'الاسم، والتواريخ، والمهل، والمسارات، وحدّ الأعضاء.',
  JudgeDashboard: 'المشاريع المسندة، والتقييمات المفتوحة، والتقييمات المرسلة.',
  JudgeProjects: 'قائمة رموز المشاريع المسندة إلى هذا المحكّم.',
  JudgeProject: 'الوصف، والحل، والوثائق، والتقرير الفني. بلا هوية للفريق.',
  JudgeEvaluate: 'ستة معايير، وتعليق، ثم إرسال الدرجة.',
}

const brief = computed(() => {
  const name = String(route.name ?? '')
  return briefs[name] ?? 'هذه الشاشة جاهزة لبياناتها.'
})
</script>

<template>
  <p class="text-sm text-clay">{{ areaLabel(route.meta.area) }}</p>
  <h1 class="mt-3 text-5xl">{{ route.meta.title }}</h1>
  <p class="mt-4 max-w-xl text-lg text-ink-soft">{{ brief }}</p>
  <div class="mt-8 rounded-[1.75rem] bg-sheet px-5 py-8">
    <p class="text-sm text-ink-soft">المسار</p>
    <p class="mt-2 font-display text-2xl" dir="ltr">{{ route.path }}</p>
  </div>
</template>
