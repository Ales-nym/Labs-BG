<script setup>
import { ref } from 'vue'

const items = ref([
  { id: 1, number: 'A-101', title: 'Доступ к 1С', systemId: 2, status: 'New' },
  { id: 2, number: 'A-102', title: 'Доступ к Jira', systemId: 1, status: 'InProgress' }
])

const statusLabels = {
  New: 'Новая',
  InProgress: 'В работе',
  Closed: 'Закрыта',
  Cancelled: 'Отменена'
}
</script>

<template>
  <main>
    <h2>Список заявок</h2>
    <table border="1" style="border-collapse: collapse; width: 100%;">
      <thead>
        <tr>
          <th>Номер</th>
          <th>Тема</th>
          <th>ID Системы</th>
          <th>Статус</th>
        </tr>
      </thead>
      <tbody>
        <tr v-for="item in items" :key="item.id">
          <td>{{ item.number }}</td>
          <td>{{ item.title }}</td>
          <td>{{ item.systemId }}</td>
          <td>{{ statusLabels[item.status] }}</td>
        </tr>
      </tbody>
    </table>
  </main>
</template>