<script setup>
import { reactive, ref } from 'vue'
import { RouterLink, useRouter } from 'vue-router'
import { addApplication } from '../ticketsStore'

const router = useRouter()
const isSubmitting = ref(false)
const errorMessage = ref('')

const form = reactive({
  title: '',
  creditProductId: '1',
  description: ''
})

function getErrorMessage(error) {
  if (error.status === 400) return 'Проверьте поля. Тема заявки должна содержать не менее 5 символов.'
  if (error.status === 500) return 'Сервер не смог обработать запрос. Попробуйте позже.'
  return 'Нет связи с сервером. Проверьте подключение и повторите попытку.'
}

async function submitForm() {
  if (isSubmitting.value) return

  isSubmitting.value = true
  errorMessage.value = ''

  try {
    await addApplication(form)
    await router.push('/')
  } catch (error) {
    errorMessage.value = getErrorMessage(error)
  } finally {
    isSubmitting.value = false
  }
}
</script>

<template>
  <main class="content narrow">
    <div class="page-heading">
      <div>
        <p class="eyebrow">НОВАЯ ЗАПИСЬ</p>
        <h1>Создание кредитной заявки</h1>
        <p class="description">Заполните основные сведения для передачи заявки на анализ.</p>
      </div>
    </div>

    <section class="panel form-panel">
      <form @submit.prevent="submitForm">
        <div class="field">
          <label for="title">Тема заявки</label>
          <input
            id="title"
            v-model.trim="form.title"
            name="title"
            type="text"
            maxlength="80"
            placeholder="Например, заявка на потребительский кредит"
            required
          />
          <small>От 5 до 80 символов</small>
        </div>

        <div class="field">
          <label for="creditProductId">Кредитный продукт</label>
          <select id="creditProductId" v-model="form.creditProductId" name="creditProductId" required>
            <option value="1">Потребительский кредит</option>
            <option value="2">Автокредит</option>
            <option value="3">Ипотечный кредит</option>
            <option value="4">Кредитная карта</option>
          </select>
        </div>

        <div class="field">
          <label for="description">Описание</label>
          <textarea
            id="description"
            v-model.trim="form.description"
            name="description"
            minlength="10"
            maxlength="500"
            rows="5"
            placeholder="Кратко опишите заявку"
            required
          ></textarea>
          <small>От 10 до 500 символов</small>
        </div>

        <p v-if="errorMessage" class="form-error" role="alert">{{ errorMessage }}</p>

        <div class="actions">
          <RouterLink class="secondary button-link" to="/">Назад</RouterLink>
          <button class="primary" type="submit" :disabled="isSubmitting">
            {{ isSubmitting ? 'Создаём…' : 'Создать заявку' }}
          </button>
        </div>
      </form>
      <p class="note">После успешного ответа сервера заявка появится в общем списке.</p>
    </section>
  </main>
</template>

<style scoped>
.form-error {
  margin: 0;
  color: #b42318;
  font-size: 13px;
  line-height: 1.5;
}
button:disabled {
  cursor: wait;
  opacity: .65;
}
</style>
