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
