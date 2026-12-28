<script setup>
import { ref, onMounted } from 'vue'
import { useRouter } from 'vue-router'
import { getTickets, getAdmins, assignExecutor, changeStatus } from '../api/tickets'
import TicketTable from '../components/TicketTable.vue'

const router = useRouter()
const items = ref([])
const screen = ref('loading')
const isAdmin = ref(false)
const admins = ref([])
const currentUserId = ref(0)

async function load() {
  screen.value = 'loading'
  try {
    const data = await getTickets()
    items.value = data
    screen.value = data.length === 0 ? 'empty' : 'data'
  } catch (e) {
    screen.value = 'error'
  }
}

onMounted(async () => {
  const token = localStorage.getItem('token')
  if (!token) {
    router.push('/login')
    return
  }

  const user = JSON.parse(localStorage.getItem('user') || 'null')
  isAdmin.value = user?.role === 'Admin'
  currentUserId.value = user?.id ?? 0

  await load()

  if (isAdmin.value) {
    try {
      admins.value = await getAdmins()
    } catch (e) {}
  }
})

async function onAssign(id, executorId) {
  try {
    await assignExecutor(id, executorId)
    await load()
  } catch (e) {
    alert(e.message)
  }
}

async function onChangeStatus(id) {
  const status = prompt('Введите статус: New / InProgress / Closed / Cancelled')
  if (!status) return
  try {
    await changeStatus(id, status)
    await load()
  } catch (e) {
    alert(e.message)
  }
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
      :current-user-id="currentUserId"
      :admins="admins"
      @assign="onAssign"
      @change-status="onChangeStatus"
    />
  </main>
</template>

<style scoped>
.state { color: #64748b; }
.error { color: #b91c1c; }
</style>