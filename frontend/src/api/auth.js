const baseUrl = import.meta.env.VITE_API_BASE_URL || 'http://localhost:5000'
const tokenKey = 'barsgr.jwt'
const userKey = 'barsgr.user'

export function getToken() {
  return localStorage.getItem(tokenKey)
}

export function saveToken(token) {
  localStorage.setItem(tokenKey, token)
}

export function getCurrentUser() {
  try {
    return JSON.parse(localStorage.getItem(userKey) || 'null')
  } catch {
    return null
  }
}

export function clearToken() {
  localStorage.removeItem(tokenKey)
  localStorage.removeItem(userKey)
}

export async function login(credentials) {
  const response = await fetch(`${baseUrl}/api/v1/auth/login`, {
    method: 'POST',
    headers: { 'Content-Type': 'application/json', Accept: 'application/json' },
    body: JSON.stringify(credentials)
  })
  const data = await response.json().catch(() => null)
  if (!response.ok) {
    const error = new Error(data?.message || 'Не удалось войти.')
    error.status = response.status
    throw error
  }
  saveToken(data.accessToken)
  localStorage.setItem(userKey, JSON.stringify({
    login: credentials.login,
    name: data.name,
    role: data.role,
    expiresAt: data.expiresAt
  }))
  return data
}

