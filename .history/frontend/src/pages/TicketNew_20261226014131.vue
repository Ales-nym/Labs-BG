<script setup>
import { ref } from 'vue'
import { useRouter } from 'vue-router'
import { addItem } from '../ticketsStore'

const router = useRouter()

const form = ref({
  title: '',
  systemId: 0,
  description: ''
})

const errors = ref({
  title: '',
  systemId: '',
  description: ''
})

function onCreate() {
  errors.value = { title: '', systemId: '', description: '' }

  const title = form.value.title.trim()
  const description = form.value.description.trim()

  if (title.length < 5 || title.length > 80) {
    errors.value.title = 'Тема: от 5 до 80 символов'
    return
  }
  if (!Number.isInteger(form.value.systemId) || form.value.systemId <= 0) {
    errors.value.systemId = 'Укажите целое число больше 0'
    return
  }
  if (description.length < 10 || description.length > 500) {
    errors.value.description = 'Описание: от 10 до 500 символов'
    return
  }

  addItem(title, form.value.systemId, description)
  form.value = { title: '', systemId: 0, description: '' }
  router.push('/')
}
</script>

<template>
  <main>
    <h2>Создание заявки</h2>
    <form @submit.prevent="onCreate">
      <p>
        <label for="title">Тема (5–80 символов):</label><br>
        <input id="title" v-model="form.title" autofocus>
        <span v-if="errors.title" style="color:red">{{ errors.title }}</span>
      </p>
      <p>
        <label for="systemId">Номер справочника системы:</label><br>
        <input id="systemId" type="number" v-model.number="form.systemId">
        <span v-if="errors.systemId" style="color:red">{{ errors.systemId }}</span>
      </p>
      <p>
        <label for="description">Описание (10–500 символов):</label><br>
        <textarea id="description" v-model="form.description" rows="4"></textarea>
        <span v-if="errors.description" style="color:red">{{ errors.description }}</span>
      </p>
      <button type="submit">Создать</button>
    </form>
  </main>
</template>