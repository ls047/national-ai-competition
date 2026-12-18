import type { UserRole } from './api'

declare module 'vue-router' {
  interface RouteMeta {
    title?: string
    area?: string
    requiresAuth?: boolean
    roles?: UserRole[]
  }
}
