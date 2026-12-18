import { computed, ref } from 'vue'
import { defineStore } from 'pinia'
import http, { tokenKey } from '@/api/http'
import { endpoints } from '@/api/endpoints'
import type { ApiResponse, AuthSession, AuthUser, LoginRequest, RegisterRequest, UserRole } from '@/types/api'

const userKey = 'naic.user'

function readStoredUser(): AuthUser | null {
  const raw = localStorage.getItem(userKey)
  if (!raw) return null
  try {
    return JSON.parse(raw) as AuthUser
  } catch {
    localStorage.removeItem(userKey)
    return null
  }
}

export const useAuthStore = defineStore('auth', () => {
  const accessToken = ref<string | null>(localStorage.getItem(tokenKey))
  const user = ref<AuthUser | null>(readStoredUser())

  const isAuthenticated = computed(() => Boolean(accessToken.value))

  function persist(session: AuthSession) {
    accessToken.value = session.accessToken
    user.value = session.user
    localStorage.setItem(tokenKey, session.accessToken)
    localStorage.setItem(userKey, JSON.stringify(session.user))
  }

  function clear() {
    accessToken.value = null
    user.value = null
    localStorage.removeItem(tokenKey)
    localStorage.removeItem(userKey)
  }

  function hasAnyRole(roles: readonly UserRole[]) {
    return roles.some((role) => user.value?.roles.includes(role))
  }

  async function register(request: RegisterRequest) {
    const { data } = await http.post<ApiResponse<AuthSession>>(endpoints.auth.register, request)
    if (data.data?.accessToken) persist(data.data)
    return data
  }

  async function login(request: LoginRequest) {
    const { data } = await http.post<ApiResponse<AuthSession>>(endpoints.auth.login, request)
    if (data.data?.accessToken) persist(data.data)
    return data
  }

  async function logout() {
    try {
      await http.post(endpoints.auth.logout)
    } catch {
      // Local session is cleared even when the API call fails.
    }
    clear()
  }

  async function fetchMe() {
    const { data } = await http.get<ApiResponse<AuthUser>>(endpoints.auth.me)
    if (data.data) {
      user.value = data.data
      localStorage.setItem(userKey, JSON.stringify(data.data))
    }
    return data
  }

  return {
    accessToken,
    user,
    isAuthenticated,
    hasAnyRole,
    register,
    login,
    logout,
    fetchMe,
  }
})
