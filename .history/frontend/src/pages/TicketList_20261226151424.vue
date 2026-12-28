<script setup>
import { ref, onMounted } from 'vue'
import { useRouter } from 'vue-router'
import { getTickets, getAdmins } from '../api/tickets'
import TicketTable from '../components/TicketTable.vue'

const router = useRouter()
const items = ref([])
const screen = ref('loading')
const isAdmin = ref(false)
const admins = ref([])

onMounted(async () => {
  const token = localStorage.getItem('token')
  if (!token) {
    router.push('/login')
    return
  }

  const user = JSON.parse(localStorage.getItem('user') || 'null')
  isAdmin.value = user?.role === 'Admin'

  screen.value = 'loading'
  try {
    const data = await getTickets()
    items.value = data
    screen.value = data.length === 0 ? 'empty' : 'data'
  } catch (e) {
    screen.value = 'error'
  }

  if (isAdmin.value) {
    try {
      admins.value = await getAdmins()
    } catch (e) {}
  }
})

function onAssign(id) {
  const options = admins.value.map(a => `${a.id} — ${a.fullName}`).join('\n')
  const input = prompt(`Введите ID исполнителя:\n${options}`)
  if (!input) return
  const token = localStorage.getItem('token')
  fetch(`${import.meta.env.VITE_API_BASE_URL}/api/requests/${id}/executor`, {
    method: 'PATCH',
    headers: {
      'Content-Type': 'application/json',
      'Authorization': `Bearer ${token}`
    },
    body: JSON.stringify({ executorId: Number(input) })
  }).then(() => location.reload())
}

function onChangeStatus(id) {
  const status = prompt('Введите статус: New / InProgress / Closed / Cancelled')
  if (!status) return
  const token = localStorage.getItem('token')
  fetch(`${import.meta.env.VITE_API_BASE_URL}/api/requests/${id}/status`, {
    method: 'PATCH',
    headers: {
      'Content-Type': 'application/json',
      'Authorization': `Bearer ${token}`
    },
    body: JSON.stringify({ status })
  }).then(() => location.reload())
}
</script>

<template>
  <main>
    <h2>Список заявок</h2>

    <p v-if="screen === 'loading'" class="state">Загрузка...</p>
    <p v-else-if="screen === 'empty'" class="state">Записей пока нет</p>
    <p v-else-if="screen === 'error'" class="state error">Не удалось загрузить список</p>
    <TicketTable
      v-else-if="screen === 'data'"
      :items="items"
      :is-admin="isAdmin"
      @assign="onAssign"
      @change-status="onChangeStatus"
    />
  </main>
</template>

<style scoped>
.state { color: #64748b; }
.error { color: #b91c1c; }
</style>