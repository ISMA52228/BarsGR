import { ref } from 'vue'
import {
  assignTicket,
  changeTicketStatus,
  createTicket,
  getTickets
} from './api/tickets'

export const applications = ref([])

export const statusLabels = {
  New: 'Новая',
  InProgress: 'На анализе',
  Closed: 'Завершена',
  Cancelled: 'Отменена'
}

export async function loadApplications() {
  const items = await getTickets()
  applications.value = items
  return items
}

export async function addApplication(data) {
  const created = await createTicket({
    title: data.title,
    creditProductId: Number(data.creditProductId),
    description: data.description
  })

  applications.value.unshift(created)
  return created
}

export async function assignApplication(id, assigneeId) {
  const updated = await assignTicket(id, assigneeId)
  applications.value = applications.value.map((item) => item.id === id ? updated : item)
  return updated
}

export async function changeApplicationStatus(id, status) {
  const updated = await changeTicketStatus(id, status)
  applications.value = applications.value.map((item) => item.id === id ? updated : item)
  return updated
}

