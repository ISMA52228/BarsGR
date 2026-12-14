const delay = (ms) => new Promise((resolve) => setTimeout(resolve, ms))

let nextId = 3
let forceServerError = false
let forceNetworkError = false

const tickets = [
  {
    id: 1,
    number: 'CR-2026-001',
    title: 'Заявка на потребительский кредит',
    creditProductId: 1,
    description: 'Анализ заявки на потребительский кредит',
    status: 'New',
    createdByUserId: 2,
    assigneeId: null
  },
  {
    id: 2,
    number: 'CR-2026-002',
    title: 'Заявка на автокредит',
    creditProductId: 2,
    description: 'Анализ заявки на автокредит',
    status: 'InProgress',
    createdByUserId: 2,
    assigneeId: 3
  }
]

export function setMockForce500(value) {
  forceServerError = Boolean(value)
}

export function setMockNetworkError(value) {
  forceNetworkError = Boolean(value)
}

function throwNetworkErrorIfEnabled() {
  if (forceNetworkError) {
    throw new TypeError('Failed to fetch')
  }
}

export async function mockGetTickets() {
  await delay(500)
  throwNetworkErrorIfEnabled()

  if (forceServerError) {
    return {
      ok: false,
      status: 500,
      data: { message: 'Внутренняя ошибка сервера' }
    }
  }

  return {
    ok: true,
    status: 200,
    data: [...tickets]
  }
}

export async function mockCreateTicket(body) {
  await delay(500)
  throwNetworkErrorIfEnabled()

  if (!body.title || body.title.trim().length < 5) {
    return {
      ok: false,
      status: 400,
      data: { message: 'Тема заявки должна содержать не менее 5 символов' }
    }
  }

  if (forceServerError) {
    return {
      ok: false,
      status: 500,
      data: { message: 'Внутренняя ошибка сервера' }
    }
  }

  const created = {
    id: nextId,
    number: `CR-2026-${String(nextId).padStart(3, '0')}`,
    title: body.title.trim(),
    creditProductId: Number(body.creditProductId),
    description: body.description.trim(),
    status: 'New',
    createdByUserId: 2,
    assigneeId: null
  }

  nextId += 1
  tickets.unshift(created)

  return {
    ok: true,
    status: 201,
    data: created
  }
}

export async function mockGetAnalysts() {
  await delay(100)
  throwNetworkErrorIfEnabled()
  return [{ id: 2, name: 'Мария Иванова', login: 'engineer', role: 'CreditAnalyst' }]
}

export async function mockAssignTicket(id, assigneeId) {
  await delay(100)
  throwNetworkErrorIfEnabled()
  const ticket = tickets.find((item) => item.id === Number(id))
  if (!ticket) throw Object.assign(new Error('Заявка не найдена'), { status: 404 })
  if (Number(assigneeId) !== 2) throw Object.assign(new Error('Аналитик не найден'), { status: 400 })
  ticket.assigneeId = Number(assigneeId)
  return { ...ticket }
}

export async function mockChangeTicketStatus(id, status) {
  await delay(100)
  throwNetworkErrorIfEnabled()
  const ticket = tickets.find((item) => item.id === Number(id))
  if (!ticket) throw Object.assign(new Error('Заявка не найдена'), { status: 404 })
  const allowed = ticket.status === 'New' && status === 'InProgress'
    || ticket.status === 'InProgress' && status === 'Closed'
  if (!allowed) throw Object.assign(new Error('Недопустимый переход статуса'), { status: 409 })
  ticket.status = status
  return { ...ticket }
}

