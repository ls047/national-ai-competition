import { createRouter, createWebHistory } from 'vue-router'
import type { RouteRecordRaw } from 'vue-router'
import type { UserRole } from '@/types/api'
import { useAuthStore } from '@/stores/auth'

const workspace = () => import('@/pages/app/WorkspacePage.vue')

const adminRoles: UserRole[] = ['SuperAdministrator', 'OrganizationAdministrator']
const reviewRoles: UserRole[] = [...adminRoles, 'TechnicalCommittee']

const routes: RouteRecordRaw[] = [
  {
    path: '/',
    component: () => import('@/components/layout/PublicLayout.vue'),
    children: [
      { path: '', name: 'Home', component: () => import('@/pages/public/HomePage.vue'), meta: { title: 'الرئيسية', area: 'Public' } },
      { path: 'competition', name: 'Competition', component: () => import('@/pages/public/CompetitionPage.vue'), meta: { title: 'نظرة عامة', area: 'Public' } },
      { path: 'tracks', name: 'Tracks', component: () => import('@/pages/public/TracksPage.vue'), meta: { title: 'المسارات', area: 'Public' } },
      { path: 'rules', name: 'Rules', component: () => import('@/pages/public/RulesPage.vue'), meta: { title: 'القواعد', area: 'Public' } },
      { path: 'announcements', name: 'Announcements', component: () => import('@/pages/public/AnnouncementsPage.vue'), meta: { title: 'الإعلانات', area: 'Public' } },
      { path: 'results', name: 'Results', component: () => import('@/pages/public/ResultsPage.vue'), meta: { title: 'النتائج المنشورة', area: 'Public' } },
      { path: 'results/software', name: 'SoftwareResults', component: () => import('@/pages/public/ResultsPage.vue'), meta: { title: 'ترتيب البرمجيات', area: 'Public' } },
      { path: 'results/hardware', name: 'HardwareResults', component: () => import('@/pages/public/ResultsPage.vue'), meta: { title: 'ترتيب الأجهزة', area: 'Public' } },
      { path: 'results/project/:code', name: 'ResultProject', component: () => import('@/pages/public/ResultsPage.vue'), meta: { title: 'نتيجة المشروع', area: 'Public' } },
      { path: 'login', name: 'Login', component: () => import('@/pages/public/LoginPage.vue'), meta: { title: 'دخول', area: 'Public' } },
      { path: 'register', name: 'Register', component: () => import('@/pages/public/RegisterPage.vue'), meta: { title: 'تسجيل', area: 'Public' } },
    ],
  },
  {
    path: '/participant',
    component: () => import('@/components/layout/DashboardLayout.vue'),
    meta: { area: 'Participant', requiresAuth: true, roles: ['Participant'] },
    children: [
      { path: 'dashboard', name: 'ParticipantDashboard', component: workspace, meta: { title: 'لوحة المشارك' } },
      { path: 'team', name: 'ParticipantTeam', component: workspace, meta: { title: 'الفريق' } },
      { path: 'team/members', name: 'ParticipantMembers', component: workspace, meta: { title: 'أعضاء الفريق' } },
      { path: 'project', name: 'ParticipantProject', component: workspace, meta: { title: 'المشروع' } },
      { path: 'project/submit', name: 'ParticipantSubmit', component: workspace, meta: { title: 'تسليم المشروع' } },
      { path: 'project/status', name: 'ParticipantStatus', component: workspace, meta: { title: 'حالة المشروع' } },
      { path: 'notifications', name: 'ParticipantNotifications', component: workspace, meta: { title: 'الإشعارات' } },
    ],
  },
  {
    path: '/admin',
    component: () => import('@/components/layout/DashboardLayout.vue'),
    meta: { area: 'Administration', requiresAuth: true, roles: adminRoles },
    children: [
      { path: 'dashboard', name: 'AdminDashboard', component: workspace, meta: { title: 'لوحة الإدارة' } },
      { path: 'users', name: 'AdminUsers', component: workspace, meta: { title: 'المستخدمون' } },
      { path: 'teams', name: 'AdminTeams', component: workspace, meta: { title: 'الفرق' } },
      { path: 'projects', name: 'AdminProjects', component: workspace, meta: { title: 'المشاريع' } },
      { path: 'projects/:id', name: 'AdminProject', component: workspace, meta: { title: 'تفاصيل المشروع' } },
      { path: 'reviews', name: 'AdminReviews', component: workspace, meta: { title: 'الفحص الفني', roles: reviewRoles } },
      { path: 'judges', name: 'AdminJudges', component: workspace, meta: { title: 'المحكّمون' } },
      { path: 'assignments', name: 'AdminAssignments', component: workspace, meta: { title: 'إسناد المحكّمين' } },
      { path: 'results', name: 'AdminResults', component: workspace, meta: { title: 'اعتماد النتائج' } },
      { path: 'competition-settings', name: 'CompetitionSettings', component: workspace, meta: { title: 'إعدادات المسابقة' } },
    ],
  },
  {
    path: '/judge',
    component: () => import('@/components/layout/DashboardLayout.vue'),
    meta: { area: 'Judge', requiresAuth: true, roles: ['Judge'] },
    children: [
      { path: 'dashboard', name: 'JudgeDashboard', component: workspace, meta: { title: 'لوحة المحكّم' } },
      { path: 'projects', name: 'JudgeProjects', component: workspace, meta: { title: 'المشاريع المسندة' } },
      { path: 'projects/:id', name: 'JudgeProject', component: workspace, meta: { title: 'مشروع مجهول' } },
      { path: 'evaluate/:id', name: 'JudgeEvaluate', component: workspace, meta: { title: 'تقييم المشروع' } },
    ],
  },
]

const router = createRouter({
  history: createWebHistory(),
  routes,
  scrollBehavior() {
    return { top: 0 }
  },
})

router.beforeEach((to) => {
  const auth = useAuthStore()

  if (to.meta.requiresAuth && !auth.isAuthenticated) {
    return { name: 'Login', query: { redirect: to.fullPath } }
  }

  const roles = to.meta.roles
  if (roles?.length && auth.user && !auth.hasAnyRole(roles)) {
    return { name: 'Home' }
  }

  return true
})

router.afterEach((to) => {
  document.title = to.meta.title
    ? `${to.meta.title} · المسابقة الوطنية للذكاء الاصطناعي`
    : 'المسابقة الوطنية للذكاء الاصطناعي'
})

export default router
