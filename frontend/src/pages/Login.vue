<script setup>
import { ref } from 'vue'
import { useRouter } from 'vue-router'
import { loginUser } from '../api/auth.js'

const router = useRouter()

const login = ref('')
const password = ref('')
const errorMessage = ref('')
const isSubmitting = ref(false)

async function onSubmit() {
  if (isSubmitting.value) return

  errorMessage.value = ''
  isSubmitting.value = true

  try {
    await loginUser(login.value.trim(), password.value)
    router.push('/')
  } catch (error) {
    if (error.status === 401) {
      errorMessage.value = 'Неверный логин или пароль'
    } else {
      errorMessage.value = 'Не удалось выполнить вход'
    }
  } finally {
    isSubmitting.value = false
  }
}
</script>

<template>
  <section>
    <h2>Вход в систему</h2>

    <form @submit.prevent="onSubmit">
      <label for="login">Логин</label>
      <input
        id="login"
        v-model="login"
        required
      >

      <label for="password">Пароль</label>
      <input
        id="password"
        v-model="password"
        type="password"
        required
      >

      <p v-if="errorMessage" class="error">
        {{ errorMessage }}
      </p>

      <button type="submit" :disabled="isSubmitting">
        {{ isSubmitting ? 'Вход…' : 'Войти' }}
      </button>
    </form>
  </section>
</template>

<style scoped>
label {
  display: block;
  margin-top: 10px;
}

input {
  display: block;
  margin-top: 5px;
}

.error {
  color: red;
}
</style>