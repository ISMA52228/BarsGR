<script setup>
import { computed, ref } from 'vue'
import { statusLabels } from '../ticketsStore'

const props = defineProps({
  items: { type: Array, required: true },
  role: { type: String, default: '' },
  analysts: { type: Array, default: () => [] },
  busyId: { type: Number, default: null }
})

const emit = defineEmits(['assign', 'change-status'])
const selectedAssignees = ref({})
const analystNames = computed(() => new Map(props.analysts.map((person) => [person.id, person.name])))

function initialAssignee(item) {
  return selectedAssignees.value[item.id] ?? item.assigneeId ?? ''
}

function assign(item) {
  const assigneeId = Number(initialAssignee(item))
  if (assigneeId > 0) emit('assign', item.id, assigneeId)
}
</script>

<template>
  <div class="table-wrap">
    <table>
      <thead>
        <tr>
          <th>ID</th>
          <th>Номер</th>
          <th>Тема заявки</th>
          <th>Описание</th>
          <th>Кредитный продукт</th>
          <th>Исполнитель</th>
          <th>Статус</th>
          <th>Действие</th>
        </tr>
      </thead>
      <tbody>
        <tr v-for="item in items" :key="item.id">
          <td>{{ item.id }}</td>
          <td class="number">{{ item.number }}</td>
          <td>{{ item.title }}</td>
          <td>{{ item.description }}</td>
          <td>{{ item.creditProductId }}</td>
          <td>
            <template v-if="role === 'CreditManager'">
              <div class="assignment-control">
                <select v-model="selectedAssignees[item.id]" :aria-label="'Исполнитель заявки ' + item.number">
                  <option disabled value="">Выберите аналитика</option>
                  <option v-for="analyst in analysts" :key="analyst.id" :value="analyst.id">
                    {{ analyst.name }}
                  </option>
                </select>
                <button class="secondary compact" type="button" :disabled="busyId === item.id" @click="assign(item)">
                  {{ item.assigneeId ? 'Переназначить' : 'Назначить' }}
                </button>
              </div>
              <small v-if="item.assigneeId">Назначен: {{ analystNames.get(item.assigneeId) || `ID ${item.assigneeId}` }}</small>
            </template>
            <span v-else>{{ item.assigneeId ? analystNames.get(item.assigneeId) || `ID ${item.assigneeId}` : 'Не назначен' }}</span>
          </td>
          <td>
            <span class="status" :class="'status-' + item.status.toLowerCase()">
              {{ statusLabels[item.status] || item.status }}
            </span>
          </td>
          <td>
            <button
              v-if="role === 'CreditAnalyst' && item.status === 'New'"
              class="primary compact"
              type="button"
              :disabled="busyId === item.id"
              @click="emit('change-status', item.id, 'InProgress')"
            >Взять в работу</button>
            <button
              v-else-if="role === 'CreditAnalyst' && item.status === 'InProgress'"
              class="primary compact"
              type="button"
              :disabled="busyId === item.id"
              @click="emit('change-status', item.id, 'Closed')"
            >Завершить</button>
            <span v-else class="muted">—</span>
          </td>
        </tr>
        <tr v-if="items.length === 0">
          <td colspan="8" class="empty-state">Заявок пока нет</td>
        </tr>
      </tbody>
    </table>
  </div>
</template>

<style scoped>
.assignment-control { display: flex; min-width: 230px; gap: 6px; }
.assignment-control select { max-width: 160px; border: 1px solid #dfe4ec; border-radius: 8px; padding: 6px; background: #fff; }
.compact { min-height: 34px; padding: 0 10px; white-space: nowrap; }
button:disabled { cursor: wait; opacity: .65; }
</style>

