<script setup>
import { ref, onMounted } from 'vue'
import { getTickets } from '../api/tickets'
import TicketTable from '../components/TicketTable.vue'

const items = ref([])
const screen = ref('loading')

onMounted(async () => {
  screen.value = 'loading'
  try {
    const data = await getTickets()
    items.value = data
    screen.value = data.length === 0 ? 'empty' : 'data'
  } catch (e) {
    screen.value = 'error'
  }
})
</script>

<template>
  <main>
    <h2>Список заявок</h2>

    <p v-if="screen === 'loading'" class="state">Загрузка...</p>
    <p v-else-if="screen === 'empty'" class="state">Записей пока нет</p>
    <p v-else-if="screen === 'error'" class="state error">Не удалось загрузить список</p>
    <TicketTable v-else-if="screen === 'data'" :items="items" />
  </main>
</template>

<style scoped>
.state { color: #64748b; }
.error { color: #b91c1c; }
</style>