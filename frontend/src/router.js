import { createRouter, createWebHistory } from 'vue-router'
import TicketList from './pages/TicketList.vue'
import TicketNew from './pages/TicketNew.vue'
import Login from './pages/Login.vue'
import { getCurrentUser, getToken } from './api/auth'

const routes = [
  { path: '/', component: TicketList },
  { path: '/new', component: TicketNew, meta: { roles: ['CreditManager'] } },
  { path: '/login', component: Login }
]

const router = createRouter({
  history: createWebHistory(),
  routes
})

router.beforeEach((to) => {
  if (to.path !== '/login' && !getToken()) return '/login'
  const allowedRoles = to.meta.roles
  if (allowedRoles && !allowedRoles.includes(getCurrentUser()?.role)) return '/'
})

export default router

