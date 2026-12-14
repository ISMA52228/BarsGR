<script setup>
import { onMounted, ref } from 'vue'
import { RouterLink } from 'vue-router'
import TicketTable from '../components/TicketTable.vue'
import { applications, loadApplications } from '../ticketsStore'

const screen = ref('loading')
const errorMessage = ref('')

async function refreshApplications() {
  screen.value = 'loading'
  errorMessage.value = ''

  try {
    const items = await loadApplications()
    screen.value = items.length ? 'data' : 'empty'
  } catch (error) {
    screen.value = 'error'
    if (error.status === 400) {
      errorMessage.value = 'Запрос составлен некорректно. Обновите страницу и повторите попытку.'
    } else if (error.status === 500) {
      errorMessage.value = 'Сервер не смог обработать запрос'
    } else {
      errorMessage.value = 'Нет связи с сервером. Проверьте подключение и повторите попытку.'
    }
  }
}

onMounted(refreshApplications)
</script>

<template>
  <main class="content">
    <div class="page-heading">
      <div>
        <p class="eyebrow">УПРАВЛЕНИЕ КРЕДИТНЫМ ПОРТФЕЛЕМ</p>
        <h1>Кредитные заявки</h1>
        <p class="description">Список заявок, переданных на анализ кредитного риска.</p>
      </div>
      <RouterLink class="primary button-link" to="/new">+ Создать заявку</RouterLink>
    </div>

    <section class="panel" aria-labelledby="list-title">
      <div class="panel-heading">
        <h2 id="list-title">Все заявки</h2>
        <span class="muted" v-if="screen === 'data'">{{ applications.length }} записи</span>
      </div>

      <p v-if="screen === 'loading'" class="empty-state" role="status">Загрузка заявок…</p>
      <p v-else-if="screen === 'empty'" class="empty-state">Записей пока нет</p>
      <div v-else-if="screen === 'error'" class="empty-state" role="alert">
        <p>{{ errorMessage }}</p>
        <button class="secondary" type="button" @click="refreshApplications">Повторить</button>
      </div>
      <TicketTable v-else :items="applications" />
    </section>

    <p class="note">Данные загружаются через API-модуль. Режим задаётся в frontend/.env.</p>
  </main>
</template>
