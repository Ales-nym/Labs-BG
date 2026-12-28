<script setup>
import { ref } from 'vue'
import { useRouter } from 'vue-router'
import AppHeader from './components/AppHeader.vue'

const router = useRouter()
const user = ref(JSON.parse(localStorage.getItem('user') || 'null'))

function logout() {
  localStorage.removeItem('token')
  localStorage.removeItem('user')
  user.value = null
  router.push('/login')
}
</script>

<template>
  <AppHeader />
  <div class="user-bar" v-if="user">
    <span>{{ user.fullName }} ({{ user.role }})</span>
    <button @click="logout">Выйти</button>
  </div>
  <router-view />
</template>

<style>
* { box-sizing: border-box; }
body {
  margin: 0;
  font-family: system-ui, -apple-system, 'Segoe UI', Roboto, sans-serif;
  background: #f5f7fb;
  color: #1f2937;
}
main {
  max-width: 960px;
  margin: 2rem auto;
  padding: 0 1rem;
}
h1, h2 { margin-top: 0; }
button {
  cursor: pointer;
  border: none;
  border-radius: 6px;
  padding: .55rem 1.1rem;
  background: #2563eb;
  color: #fff;
  font-size: .95rem;
}
button:hover { background: #1d4ed8; }
button:disabled { background: #93c5fd; cursor: not-allowed; }
input, textarea {
  width: 100%;
  padding: .55rem .7rem;
  border: 1px solid #d1d5db;
  border-radius: 6px;
  font: inherit;
  background: #fff;
}
input:focus, textarea:focus {
  outline: 2px solid #93c5fd;
  border-color: #2563eb;
}
label { font-weight: 600; font-size: .9rem; }
p { margin: .8rem 0; }

.user-bar {
  max-width: 960px;
  margin: 0 auto;
  padding: .5rem 1rem;
  display: flex;
  justify-content: flex-end;
  gap: 1rem;
  align-items: center;
  color: #475569;
  font-size: .9rem;
}
</style>