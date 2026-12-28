<script setup>
import { ref } from 'vue'
import { useRouter } from 'vue-router'
import { login } from '../services/auth'

const router = useRouter()
const loginValue = ref('')
const password = ref('')
const error = ref('')

async function onSubmit() {
  error.value = ''
  try {
    await login(loginValue.value, password.value)
    router.push('/')
  } catch (e) {
    error.value = e.message
  }
}
</script>

<template>
  <main>
    <h2>Вход в систему</h2>
    <form @submit.prevent="onSubmit">
      <p>
        <label for="login">Логин:</label><br>
        <input id="login" v-model="loginValue" autofocus>
      </p>
      <p>
        <label for="password">Пароль:</label><br>
        <input id="password" type="password" v-model="password">
      </p>
      <p v-if="error" style="color:red">{{ error }}</p>
      <button type="submit">Войти</button>
    </form>
  </main>
</template>