
<script setup>
import { ref } from 'vue'
import { useRouter } from 'vue-router'

const router = useRouter()

const login = ref('')
const password = ref('')

function onSubmit() {
  if (!login.value.trim() || !password.value.trim()) {
    return
  }

  router.push('/')
}
</script>

<template>
  <section>
    <h2>Вход</h2>

    <form @submit.prevent="onSubmit">
      <label for="login">Логин</label>
      <input
        id="login"
        v-model="login"
        name="login"
        required
      >

      <label for="password">Пароль</label>
      <input
        id="password"
        v-model="password"
        name="password"
        type="password"
        required
      >

      <button type="submit">Войти</button>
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
</style>
