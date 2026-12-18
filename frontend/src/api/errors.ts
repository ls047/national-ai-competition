import axios from 'axios'

export function arabicError(error: unknown, fallback: string) {
  if (axios.isAxiosError(error) && error.response?.status === 501) {
    return 'هذه العملية غير مكتملة بعد.'
  }
  return fallback
}
