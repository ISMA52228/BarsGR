import { mockCreateTicket, mockGetTickets } from './mockTickets'
import { getToken } from './auth'

const USE_MOCK = import.meta.env.VITE_USE_MOCK !== 'false'
const baseUrl = import.meta.env.VITE_API_BASE_URL || 'http://localhost:5000'
const resourceUrl = `${baseUrl}/api/v1/credit-risk-requests`

function createHttpError(status, data) {
  const error = new Error(data?.message || `Ошибка HTTP ${status}`)
  error.status = status
  error.data = data
  return error
}

async function readResponse(response) {
  const data = await response.json().catch(() => null)
  if (!response.ok) throw createHttpError(response.status, data)
  return data
}

function authHeaders(headers = {}) {
  const token = getToken()
  return token ? { ...headers, Authorization: `Bearer ${token}` } : headers
}

export async function getTickets() {
  if (USE_MOCK) {
    const response = await mockGetTickets()
    if (!response.ok) throw createHttpError(response.status, response.data)
    return response.data
  }
  const response = await fetch(resourceUrl, {
    headers: authHeaders({ Accept: 'application/json' })
  })
  return readResponse(response)
}

export async function createTicket(body) {
  if (USE_MOCK) {
    const response = await mockCreateTicket(body)
    if (!response.ok) throw createHttpError(response.status, response.data)
    return response.data
  }
  const response = await fetch(resourceUrl, {
    method: 'POST',
    headers: authHeaders({
      'Content-Type': 'application/json',
      Accept: 'application/json'
    }),
    body: JSON.stringify(body)
  })
  return readResponse(response)
}
