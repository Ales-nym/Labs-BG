<script setup>
import { ref, computed } from 'vue'
import { useRouter } from 'vue-router'
import { login } from '../services/auth'

const router = useRouter()
const loginValue = ref('')
const password = ref('')
const error = ref('')

const user = ref(JSON.parse(localStorage.getItem('user') || 'null'))
const isLoggedIn = computed(() => !!localStorage.getItem('token') && !!user.value)

async function onSubmit() {
  error.value = ''
  try {
    const data = await login(loginValue.value, password.value)
    user.value = data.user
    router.push('/')
  } catch (e) {
    error.value = e.message
  }
}

function logout() {
  localStorage.removeItem('token')
  localStorage.removeItem('user')
  user.value = null
  router.push('/login')
}
</script>

<template>
  <main>
    <h2>Вход в систему</h2>

    <div v-if="isLoggedIn" class="card">
      <p>Вы вошли как <b>{{ user?.fullName }}</b> ({{ user?.role }}).</p>
      <button @click="logout">Выйти</button>
    </div>

    <form v-else @submit.prevent="onSubmit" class="card">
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