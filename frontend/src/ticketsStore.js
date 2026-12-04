import { ref } from 'vue'
import { getTickets, createTicket } from './api/tickets'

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
