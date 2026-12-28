<script setup>
defineProps({
  items: { type: Array, required: true }
})

const statusLabels = {
  New: 'Новая',
  InProgress: 'В работе',
  Closed: 'Закрыта',
  Cancelled: 'Отменена'
}
</script>

<template>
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
</template>