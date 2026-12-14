import {
  mockAssignTicket,
  mockChangeTicketStatus,
  mockCreateTicket,
  mockGetAnalysts,
  mockGetTickets
} from './mockTickets'
import { getToken } from './auth'

const USE_MOCK = import.meta.env.VITE_USE_MOCK !== 'false'
const baseUrl = import.meta.env.VITE_API_BASE_URL || 'http://localhost:5000'
const resourceUrl = `${baseUrl}/api/v1/credit-risk-requests`

function authHeaders(headers = {}) {
  const token = getToken()
  return {
    ...headers,
    ...(token ? { Authorization: `Bearer ${token}` } : {})
  }
}

function createHttpError(status, data) {
  const error = new Error(data?.message || `Ошибка HTTP ${status}`)
  error.status = status
  error.data = data
  return error
}

async function readResponse(response) {
  const data = await response.json().catch(() => null)

  if (!response.ok) {
    throw createHttpError(response.status, data)
  }

  return data
}

export async function getTickets() {
  if (USE_MOCK) {
    const response = await mockGetTickets()
    if (!response.ok) throw createHttpError(response.status, response.data)
    return response.data
  }

  const token = getToken()
  const response = await fetch(resourceUrl, {
    headers: {
      Accept: 'application/json',
      ...(token ? { Authorization: `Bearer ${token}` } : {})
    }
  })

  return readResponse(response)
}

export async function createTicket(body) {
  if (USE_MOCK) {
    const response = await mockCreateTicket(body)
    if (!response.ok) throw createHttpError(response.status, response.data)
    return response.data
  }

  const token = getToken()
  const response = await fetch(resourceUrl, {
    method: 'POST',
    headers: {
      'Content-Type': 'application/json',
      Accept: 'application/json',
      ...(token ? { Authorization: `Bearer ${token}` } : {})
    },
    body: JSON.stringify(body)
  })

  return readResponse(response)
}

export async function getAnalysts() {
  if (USE_MOCK) return mockGetAnalysts()
  const response = await fetch(`${baseUrl}/api/v1/users/analysts`, {
    headers: authHeaders({ Accept: 'application/json' })
  })
  return readResponse(response)
}

export async function assignTicket(id, assigneeId) {
  if (USE_MOCK) return mockAssignTicket(id, assigneeId)
  const response = await fetch(`${resourceUrl}/${id}/assignee`, {
    method: 'PATCH',
    headers: authHeaders({
      'Content-Type': 'application/json',
      Accept: 'application/json'
    }),
    body: JSON.stringify({ assigneeId })
  })
  return readResponse(response)
}

export async function changeTicketStatus(id, status) {
  if (USE_MOCK) return mockChangeTicketStatus(id, status)
  const response = await fetch(`${resourceUrl}/${id}/status`, {
    method: 'PATCH',
    headers: authHeaders({
      'Content-Type': 'application/json',
      Accept: 'application/json'
    }),
    body: JSON.stringify({ status })
  })
  return readResponse(response)
}

