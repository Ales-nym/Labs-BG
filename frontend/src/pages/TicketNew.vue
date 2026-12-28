<script setup>
import { ref, onMounted } from 'vue'
import { useRouter } from 'vue-router'
import { createTicket } from '../api/tickets'

const router = useRouter()

onMounted(() => {
  if (!localStorage.getItem('token')) {
    router.push('/login')
  }
})

const form = ref({ title: '', systemId: 0, description: '' })
const errors = ref({ title: '', systemId: '', description: '' })
const isSubmitting = ref(false)
const submitError = ref('')

async function onCreate() {
  if (isSubmitting.value) return
  isSubmitting.value = true
  submitError.value = ''
  errors.value = { title: '', systemId: '', description: '' }

  const title = form.value.title.trim()
  const description = form.value.description.trim()

  if (title.length < 5 || title.length > 80) {
    errors.value.title = 'Тема: от 5 до 80 символов'
    isSubmitting.value = false
    return
  }
  if (!Number.isInteger(form.value.systemId) || form.value.systemId <= 0) {
    errors.value.systemId = 'Укажите целое число больше 0'
    isSubmitting.value = false
    return
  }
  if (description.length < 10 || description.length > 500) {
    errors.value.description = 'Описание: от 10 до 500 символов'
    isSubmitting.value = false
    return
  }

  try {
    await createTicket({
      title,
      systemId: form.value.systemId,
      description
    })
    router.push('/')
  } catch (e) {
    submitError.value = e.message
  } finally {
    isSubmitting.value = false
  }
}
</script>

<template>
  <main>
    <h2>Создание заявки</h2>
    <form @submit.prevent="onCreate" class="card">
      <p>
        <label for="title">Тема (5–80 символов)</label>
        <input id="title" v-model="form.title" autofocus>
        <span v-if="errors.title" class="err">{{ errors.title }}</span>
      </p>
      <p>
        <label for="systemId">Номер справочника системы</label>
        <input id="systemId" type="number" v-model.number="form.systemId">
        <span v-if="errors.systemId" class="err">{{ errors.systemId }}</span>
      </p>
      <p>
        <label for="description">Описание (10–500 символов)</label>
        <textarea id="description" v-model="form.description" rows="4"></textarea>
        <span v-if="errors.description" class="err">{{ errors.description }}</span>
      </p>

      <p v-if="submitError" class="err">{{ submitError }}</p>

      <button type="submit" :disabled="isSubmitting">
        {{ isSubmitting ? 'Создаём...' : 'Создать' }}
      </button>
    </form>
  </main>
</template>

<style scoped>
.card {
  background: #fff;
  border-radius: 10px;
  padding: 1.2rem 1.4rem;
  box-shadow: 0 1px 4px rgba(0,0,0,.08);
  max-width: 560px;
}
.err { display: block; color: #b91c1c; font-size: .85rem; margin-top: .3rem; }
</style>