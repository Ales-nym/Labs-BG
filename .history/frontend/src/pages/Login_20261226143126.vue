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
    <form @submit.prevent="onSubmit" class="card">
      <p>
        <label for="login">Логин</label>
        <input id="login" v-model="loginValue" autofocus>
      </p>
      <p>
        <label for="password">Пароль</label>
        <input id="password" type="password" v-model="password">
      </p>
      <p v-if="error" class="err">{{ error }}</p>
      <button type="submit">Войти</button>
    </form>
  </main>
</template>

<style scoped>
.card {
  background: #fff;
  border-radius: 10px;
  padding: 1.2rem 1.4rem;
  box-shadow: 0 1px 4px rgba(0,0,0,.08);
  max-width: 420px;
}
.err { color: #b91c1c; font-size: .85rem; }
</style>