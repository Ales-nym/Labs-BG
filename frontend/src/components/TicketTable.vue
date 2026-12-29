<script setup>
import { ref } from 'vue'

const props = defineProps({
  items: { type: Array, required: true },
  isAdmin: { type: Boolean, default: false },
  isEmployee: { type: Boolean, default: false },
  currentUserId: { type: Number, default: 0 },
  admins: { type: Array, default: () => [] }
})

const emit = defineEmits(['assign', 'changeStatus'])

const statusLabels = {
  New: 'Новая',
  InProgress: 'В работе',
  Resolved: 'Решена',
  Closed: 'Закрыта'
}

const adminStatuses = [
  { code: 'New', label: 'Новая' },
  { code: 'Closed', label: 'Закрыта' }
]

const employeeStatuses = [
  { code: 'InProgress', label: 'В работе' },
  { code: 'Resolved', label: 'Решена' }
]

const selectedExecutor = ref({})
const selectedStatus = ref({})

function assign(id) {
  const executorId = Number(selectedExecutor.value[id])
  if (!executorId) return
  emit('assign', id, executorId)
}

function changeStatus(id) {
  const status = selectedStatus.value[id]
  if (!status) return
  emit('changeStatus', id, status)
}

function canChangeStatus(item) {
  if (props.isAdmin) return true
  if (props.isEmployee && item.executorId === props.currentUserId) return true
  return false
}

function statusOptions() {
  return props.isAdmin ? adminStatuses : employeeStatuses
}
</script>

<template>
  <div class="table-wrap">
    <table>
      <thead>
        <tr>
          <th>Номер</th>
          <th>Тема</th>
          <th>Описание</th>
          <th>Система</th>
          <th>Исполнитель</th>
          <th>Статус</th>
          <th v-if="isAdmin || isEmployee">Действия</th>
        </tr>
      </thead>
      <tbody>
        <tr v-for="item in items" :key="item.id">
          <td>{{ item.number }}</td>
          <td>{{ item.title }}</td>
          <td class="desc">{{ item.description }}</td>
          <td>{{ item.systemId }}</td>
          <td>{{ item.executorName ?? '—' }}</td>
          <td>
            <span class="status" :class="item.status">
              {{ statusLabels[item.status] || item.status }}
            </span>
          </td>
          <td v-if="isAdmin || isEmployee">
            <template v-if="isAdmin">
              <select v-model="selectedExecutor[item.id]">
                <option value="">Выбрать</option>
                <option v-for="a in admins" :key="a.id" :value="a.id">
                  {{ a.fullName }}
                </option>
              </select>
              <button @click="assign(item.id)" class="btn-sm">Назначить</button>
            </template>
            <template v-if="canChangeStatus(item)">
              <select v-model="selectedStatus[item.id]">
                <option value="">Статус</option>
                <option v-for="s in statusOptions()" :key="s.code" :value="s.code">
                  {{ s.label }}
                </option>
              </select>
              <button @click="changeStatus(item.id)" class="btn-sm">Применить</button>
            </template>
          </td>
        </tr>
      </tbody>
    </table>
  </div>
</template>

<style scoped>
.table-wrap { overflow-x: auto; }
table { width: 100%; border-collapse: collapse; background: #fff; border-radius: 10px; overflow: hidden; box-shadow: 0 1px 4px rgba(0,0,0,.08); }
th, td { padding: .7rem .9rem; text-align: left; border-bottom: 1px solid #e5e7eb; }
th { background: #f1f5f9; font-size: .85rem; text-transform: uppercase; letter-spacing: .03em; color: #475569; }
tr:last-child td { border-bottom: none; }
.desc { max-width: 320px; white-space: pre-wrap; word-break: break-word; }
.status { display: inline-block; padding: .2rem .55rem; border-radius: 999px; font-size: .8rem; font-weight: 600; }
.status.New { background: #dbeafe; color: #1d4ed8; }
.status.InProgress { background: #fef3c7; color: #b45309; }
.status.Resolved { background: #dcfce7; color: #15803d; }
.status.Closed { background: #fee2e2; color: #b91c1c; }
.btn-sm { padding: .3rem .6rem; font-size: .8rem; margin-left: .3rem; }
select { padding: .3rem; border-radius: 6px; border: 1px solid #d1d5db; }
</style>