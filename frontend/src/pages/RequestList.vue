<script setup>
import { ref, onMounted } from 'vue'
import { useRouter } from 'vue-router'
import { getRequests } from '../api/requests.js'
import { getCurrentUser, logoutUser } from '../api/auth.js'
import RequestTable from '../components/RequestTable.vue'

const router = useRouter()

const screen = ref('loading')
const items = ref([])
const currentUser = ref(null)
const errorText = ref('')

async function load() {
  screen.value = 'loading'
  errorText.value = ''

  try {
    currentUser.value = await getCurrentUser()

    const data = await getRequests()
    items.value = data

    screen.value = data.length === 0 ? 'empty' : 'data'
  } catch (e) {
    if (e.status === 401) {
      router.replace('/login')
      return
    }

    errorText.value = e.message || 'Не удалось загрузить список'
    screen.value = 'error'
  }
}

async function onLogout() {
  try {
    await logoutUser()
  } catch (e) {
    console.error(e)
  }

  currentUser.value = null
  router.push('/login')
}

onMounted(load)
</script>

<template>
  <section class="page-card">
    <div v-if="currentUser" class="user-panel">
      <div>
        <strong>{{ currentUser.fullName }}</strong>
        <span>{{ currentUser.role }}</span>
      </div>

      <button type="button" @click="onLogout">
        Выйти
      </button>
    </div>

    <h2 class="page-title">Список заявок на анализ</h2>

    <p v-if="screen === 'loading'">Загрузка…</p>
    <p v-else-if="screen === 'empty'">Записей пока нет</p>
    <p v-else-if="screen === 'error'" class="error">
      {{ errorText }}
    </p>

    <RequestTable
      v-else
      :items="items"
      :current-user="currentUser"
      @updated="load"
    />
  </section>
</template>

<style scoped>
.error {
  color: red;
}

.user-panel {
  display: flex;
  justify-content: space-between;
  align-items: center;
  margin-bottom: 20px;
  padding: 10px;
  border: 1px solid #ccc;
}

.user-panel span {
  display: block;
  font-size: 13px;
  color: #666;
}
</style>