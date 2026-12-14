<script setup>
import { onMounted, ref } from 'vue'
import { RouterLink, useRoute } from 'vue-router'
import { getCurrentUser } from '../api/auth'
import { getAnalysts } from '../api/tickets'
import TicketTable from '../components/TicketTable.vue'
import {
  applications,
  assignApplication,
  changeApplicationStatus,
  loadApplications
} from '../ticketsStore'

const route = useRoute()
const user = getCurrentUser()
const role = user?.role || ''
const screen = ref('loading')
const errorMessage = ref('')
const notice = ref('')
const analysts = ref([])
const busyId = ref(null)

function friendlyError(error) {
  if (error.status === 400) return 'Запрос некорректен. Проверьте поля и повторите попытку.'
  if (error.status === 401) return 'Сеанс завершён. Войдите в систему снова.'
  if (error.status === 403) return 'У вашей роли нет разрешения на это действие.'
  if (error.status === 404) return 'Заявка или исполнитель не найдены. Обновите список.'
  if (error.status === 409) return 'Такой переход статуса сейчас недопустим.'
  if (error.status === 500) return 'Сервер не смог обработать запрос. Попробуйте позже.'
  return 'Нет связи с сервером. Проверьте подключение и повторите попытку.'
}

async function refreshApplications() {
  screen.value = 'loading'
  errorMessage.value = ''
  try {
    const items = await loadApplications()
    screen.value = items.length ? 'data' : 'empty'
  } catch (error) {
    screen.value = 'error'
    errorMessage.value = friendlyError(error)
  }
}

async function handleAssign(id, assigneeId) {
  busyId.value = id
  errorMessage.value = ''
  notice.value = ''
  try {
    const item = await assignApplication(id, assigneeId)
    notice.value = `Заявка ${item.number} (id ${item.id}) назначена исполнителю.`
  } catch (error) {
    errorMessage.value = friendlyError(error)
  } finally {
    busyId.value = null
  }
}

async function handleStatus(id, status) {
  busyId.value = id
  errorMessage.value = ''
  notice.value = ''
  try {
    const item = await changeApplicationStatus(id, status)
    notice.value = `Заявка ${item.number} (id ${item.id}): статус «${item.status}».`
  } catch (error) {
    errorMessage.value = friendlyError(error)
  } finally {
    busyId.value = null
  }
}

onMounted(async () => {
  if (role === 'CreditManager') {
    try {
      analysts.value = await getAnalysts()
    } catch (error) {
      errorMessage.value = friendlyError(error)
    }
  }
  await refreshApplications()
})
</script>

<template>
  <main class="content">
    <div class="page-heading">
      <div>
        <p class="eyebrow">УПРАВЛЕНИЕ КРЕДИТНЫМ ПОРТФЕЛЕМ</p>
        <h1>Кредитные заявки</h1>
        <p class="description">Одна запись проходит путь от создания до анализа и сохраняется в PostgreSQL.</p>
      </div>
      <RouterLink v-if="role === 'CreditManager'" class="primary button-link" to="/new">+ Создать заявку</RouterLink>
    </div>

    <p v-if="route.query.createdId" class="success-message" role="status">
      Создана заявка id {{ route.query.createdId }}, номер {{ route.query.number }}. Сверьте этот id в Network и SQL.
    </p>
    <p v-if="notice" class="success-message" role="status">{{ notice }}</p>
    <p v-if="errorMessage" class="form-error" role="alert">{{ errorMessage }}</p>

    <section class="panel" aria-labelledby="list-title">
      <div class="panel-heading">
        <h2 id="list-title">{{ role === 'CreditAnalyst' ? 'Назначенные мне заявки' : 'Все заявки' }}</h2>
        <span class="muted" v-if="screen === 'data'">{{ applications.length }} записей</span>
      </div>

      <p v-if="screen === 'loading'" class="empty-state" role="status">Загрузка заявок…</p>
      <p v-else-if="screen === 'empty'" class="empty-state">Записей пока нет</p>
      <div v-else-if="screen === 'error'" class="empty-state" role="alert">
        <p>{{ errorMessage }}</p>
        <RouterLink v-if="errorMessage.includes('Войдите')" class="primary button-link" to="/login">Войти</RouterLink>
        <button v-else class="secondary" type="button" @click="refreshApplications">Повторить</button>
      </div>
      <TicketTable
        v-else
        :items="applications"
        :role="role"
        :analysts="analysts"
        :busy-id="busyId"
        @assign="handleAssign"
        @change-status="handleStatus"
      />
    </section>

    <p class="note">Режим API задаётся в <code>frontend/.env</code>. В Lab 12 используйте <code>VITE_USE_MOCK=false</code>.</p>
  </main>
</template>

<style scoped>
.success-message { margin: 0 0 18px; border: 1px solid #b7e4c7; border-radius: 9px; padding: 13px 16px; background: #effaf2; color: #176b3a; font-size: 13px; }
.form-error { margin: 0 0 18px; color: #b42318; font-size: 13px; }
</style>

