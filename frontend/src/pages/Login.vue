<script setup>
import { ref } from 'vue'
import { useRouter } from 'vue-router'
import { login } from '../api/auth'

const router = useRouter()
const loginName = ref('')
const password = ref('')
const isSubmitting = ref(false)
const errorMessage = ref('')

async function submitLogin() {
  if (isSubmitting.value) return
  isSubmitting.value = true
  errorMessage.value = ''
  try {
    await login({ login: loginName.value, password: password.value })
    await router.push('/')
  } catch (error) {
    errorMessage.value = error.status === 401
      ? 'Неверный логин или пароль.'
      : 'Не удалось связаться с сервером. Проверьте подключение и повторите попытку.'
  } finally {
    isSubmitting.value = false
  }
}
</script>

<template>
  <main class="content login-content">
    <section class="panel login-panel">
      <span class="brand-mark login-mark">B</span>
      <p class="eyebrow">ЛИЧНЫЙ КАБИНЕТ</p>
      <h1>Вход в систему</h1>
      <p class="description">Введите учётные данные сотрудника.</p>

      <form @submit.prevent="submitLogin">
        <div class="field">
          <label for="login">Логин</label>
          <input id="login" v-model.trim="loginName" name="login" type="text"
            autocomplete="username" placeholder="Введите логин" required />
        </div>
        <div class="field">
          <label for="password">Пароль</label>
          <input id="password" v-model="password" name="password" type="password"
            autocomplete="current-password" placeholder="Введите пароль" required />
        </div>
        <p v-if="errorMessage" class="form-error" role="alert">{{ errorMessage }}</p>
        <button class="primary full" type="submit" :disabled="isSubmitting">
          {{ isSubmitting ? 'Входим…' : 'Войти' }}
        </button>
      </form>
      <p class="note">После входа защищённые запросы отправляются с JWT Bearer.</p>
    </section>
  </main>
</template>

<style scoped>
.form-error { margin: 0 0 14px; color: #b42318; font-size: 13px; line-height: 1.5; }
button:disabled { cursor: wait; opacity: .65; }
</style>
