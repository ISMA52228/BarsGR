<script setup>
import { computed } from 'vue'
import { RouterLink, useRoute, useRouter } from 'vue-router'
import { clearToken, getCurrentUser } from '../api/auth'

const route = useRoute()
const router = useRouter()
const user = computed(() => {
  route.fullPath
  return getCurrentUser()
})

const roleNames = {
  CreditManager: 'Кредитный менеджер',
  CreditAnalyst: 'Кредитный аналитик',
  DepartmentHead: 'Руководитель'
}

function logout() {
  clearToken()
  router.push('/login')
}
</script>

<template>
  <header class="topbar">
    <RouterLink class="brand" to="/">
      <span class="brand-mark">B</span>
      BarsGR
    </RouterLink>

    <nav aria-label="Основная навигация">
      <template v-if="user">
        <RouterLink to="/" class="nav-link">Заявки</RouterLink>
        <RouterLink v-if="user.role === 'CreditManager'" to="/new" class="nav-link">Создать заявку</RouterLink>
        <span class="user-label">{{ user.name }} · {{ roleNames[user.role] || user.role }}</span>
        <button class="secondary logout-button" type="button" @click="logout">Выйти</button>
      </template>
      <RouterLink v-else to="/login" class="nav-link">Вход</RouterLink>
    </nav>
  </header>
</template>

<style scoped>
nav { align-items: center; }
.user-label { padding: 0 8px; color: #657086; font-size: 12px; }
.logout-button { min-height: 36px; padding: 0 12px; }
@media (max-width: 700px) { .user-label { padding-left: 0; } }
</style>

