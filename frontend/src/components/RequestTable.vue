<script setup>
import { ref, reactive } from 'vue'
import {
  assignAnalyst,
  changeRequestStatus
} from '../api/requests.js'

defineProps({
  items: {
    type: Array,
    required: true
  },
  currentUser: {
    type: Object,
    required: true
  }
})

const emit = defineEmits(['updated'])

const selectedAnalystId = ref(3)
const busy = reactive({})
const actionErrors = reactive({})

const statusLabels = {
  New: 'Новая',
  InProgress: 'В работе',
  Closed: 'Закрыта',
  Cancelled: 'Отменена'
}

function getStatusLabel(status) {
  return statusLabels[status] || status
}

async function onAssign(item) {
  busy[item.id] = true
  actionErrors[item.id] = ''

  try {
    await assignAnalyst(item.id, selectedAnalystId.value)
    emit('updated')
  } catch (e) {
    actionErrors[item.id] = e.message || 'Не удалось назначить аналитика'
  } finally {
    busy[item.id] = false
  }
}

async function onChangeStatus(item, status) {
  busy[item.id] = true
  actionErrors[item.id] = ''

  try {
    await changeRequestStatus(item.id, status)
    emit('updated')
  } catch (e) {
    actionErrors[item.id] = e.message || 'Не удалось изменить статус'
  } finally {
    busy[item.id] = false
  }
}
</script>

<template>
  <table>
    <thead>
      <tr>
        <th>ID</th>
        <th>Номер</th>
        <th>Тема</th>
        <th>Описание</th>
        <th>Кампания</th>
        <th>Исполнитель</th>
        <th>Статус</th>
        <th>Действия</th>
      </tr>
    </thead>

    <tbody>
      <tr v-for="item in items" :key="item.id">
        <td>{{ item.id }}</td>
        <td>{{ item.number }}</td>
        <td>{{ item.title }}</td>
        <td>{{ item.description }}</td>
        <td>{{ item.campaignId }}</td>
        <td>{{ item.assigneeUserId ?? 'Не назначен' }}</td>
        <td>{{ getStatusLabel(item.status) }}</td>

        <td>
          <div
            v-if="currentUser.role === 'AnalyticsLead' && item.status === 'New'"
          >
            <select v-model.number="selectedAnalystId">
              <option :value="3">Дмитрий Иванов (ID 3)</option>
              <option :value="4">Елена Орлова (ID 4)</option>
            </select>

            <button
              type="button"
              :disabled="busy[item.id]"
              @click="onAssign(item)"
            >
              Назначить
            </button>
          </div>

          <div
            v-else-if="
              currentUser.role === 'Analyst' &&
              item.assigneeUserId === currentUser.id
            "
          >
            <button
              v-if="item.status === 'New'"
              type="button"
              :disabled="busy[item.id]"
              @click="onChangeStatus(item, 'InProgress')"
            >
              В работу
            </button>

            <button
              v-else-if="item.status === 'InProgress'"
              type="button"
              :disabled="busy[item.id]"
              @click="onChangeStatus(item, 'Closed')"
            >
              Закрыть
            </button>
          </div>

          <span
            v-if="actionErrors[item.id]"
            class="error"
          >
            {{ actionErrors[item.id] }}
          </span>
        </td>
      </tr>
    </tbody>
  </table>
</template>

<style scoped>
table {
  border-collapse: collapse;
  width: 100%;
}

th,
td {
  border: 1px solid #ccc;
  padding: 8px;
  text-align: left;
}

select,
button {
  margin: 3px;
}

.error {
  display: block;
  color: red;
  font-size: 12px;
}
</style>