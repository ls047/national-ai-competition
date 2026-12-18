export type UserRole =
  | 'SuperAdministrator'
  | 'OrganizationAdministrator'
  | 'TechnicalCommittee'
  | 'Judge'
  | 'Participant'

export interface ApiResponse<T> {
  success: boolean
  message?: string | null
  data?: T | null
  errors?: string[] | null
}

export interface AuthUser {
  id: string
  fullName: string
  email: string
  phoneNumber?: string | null
  roles: UserRole[]
  isActive: boolean
}

export interface AuthSession {
  accessToken: string
  expiresAt: string
  user: AuthUser
}

export interface LoginRequest {
  email: string
  password: string
}

export interface RegisterRequest {
  fullName: string
  email: string
  password: string
  phoneNumber?: string
}
