export interface NavLink {
  to: string
  label: string
}

export const publicNav: NavLink[] = [
  { to: '/competition', label: 'المسابقة' },
  { to: '/tracks', label: 'المسارات' },
  { to: '/rules', label: 'القواعد' },
  { to: '/announcements', label: 'الإعلانات' },
  { to: '/results', label: 'النتائج' },
]

export const participantNav: NavLink[] = [
  { to: '/participant/dashboard', label: 'نظرة عامة' },
  { to: '/participant/team', label: 'الفريق' },
  { to: '/participant/team/members', label: 'الأعضاء' },
  { to: '/participant/project', label: 'المشروع' },
  { to: '/participant/project/submit', label: 'التسليم' },
  { to: '/participant/project/status', label: 'الحالة' },
  { to: '/participant/notifications', label: 'الإشعارات' },
]

export const adminNav: NavLink[] = [
  { to: '/admin/dashboard', label: 'نظرة عامة' },
  { to: '/admin/users', label: 'المستخدمون' },
  { to: '/admin/teams', label: 'الفرق' },
  { to: '/admin/projects', label: 'المشاريع' },
  { to: '/admin/reviews', label: 'الفحص الفني' },
  { to: '/admin/judges', label: 'المحكّمون' },
  { to: '/admin/assignments', label: 'الإسناد' },
  { to: '/admin/results', label: 'النتائج' },
  { to: '/admin/competition-settings', label: 'الإعدادات' },
]

export const reviewNav: NavLink[] = [{ to: '/admin/reviews', label: 'الفحص الفني' }]

export const judgeNav: NavLink[] = [
  { to: '/judge/dashboard', label: 'نظرة عامة' },
  { to: '/judge/projects', label: 'المشاريع المسندة' },
]

const areaLabels: Record<string, string> = {
  Public: 'عام',
  Participant: 'مشارك',
  Administration: 'الإدارة',
  Judge: 'التحكيم',
}

export function areaLabel(area?: string) {
  if (!area) return ''
  return areaLabels[area] ?? area
}

export const criteria = [
  { name: 'الابتكار والإبداع', points: 20 },
  { name: 'توظيف الذكاء الاصطناعي', points: 20 },
  { name: 'كفاءة المشروع والنتائج', points: 15 },
  { name: 'حل المشكلة والأثر المجتمعي', points: 15 },
  { name: 'العرض والتوثيق', points: 10 },
  { name: 'المعايير الفنية الخاصة بالمسار', points: 20 },
] as const
