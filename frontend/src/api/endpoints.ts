export const endpoints = {
  auth: {
    register: '/auth/register',
    login: '/auth/login',
    logout: '/auth/logout',
    me: '/auth/me',
    refresh: '/auth/refresh',
  },
  users: '/users',
  teams: '/teams',
  projects: '/projects',
  reviews: '/reviews',
  ipas: '/ipas',
  judging: '/judging',
  results: '/results',
  dashboard: {
    admin: '/dashboard/admin',
    participant: '/dashboard/participant',
    judge: '/dashboard/judge',
  },
  health: '/health',
} as const
