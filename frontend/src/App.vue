<!-- комментарии для себя -->
 <!-- всего три экрана: list, new, login -->
<script setup>
// логика
import { ref } from 'vue'

// текущий экран
const screen = ref('list')

// тестовые данные
const items = ref([
  { id: 1, number: 'A-101', title: 'Доступ к 1С', systemId: 2, status: 'New' },
  { id: 2, number: 'A-102', title: 'Доступ к Jira', systemId: 1, status: 'InProgress' }
])
</script>

<template>
  <!-- картинка -->
  <div>
    
    <!-- шапка с кнопками переключения экранов -->
    <header>
      <button type="button" @click="screen = 'list'">Список</button>
      <button type="button" @click="screen = 'new'">Создать</button>
      <button type="button" @click="screen = 'login'">Вход</button>
    </header>

    <!-- ЭКРАН 1: СПИСОК -->
    <main v-if="screen === 'list'">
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
            <td>{{ item.status }}</td>
          </tr>
        </tbody>
      </table>
    </main>

    <!-- ЭКРАН 2: СОЗДАНИЕ -->
    <main v-if="screen === 'new'">
      <h2>Создание заявки</h2>
      <form @submit.prevent>
        <p>
          <label for="title">Тема (5–80 символов):</label><br>
          <input id="title" name="title" type="text" autofocus required>
        </p>
        <p>
          <label for="systemId">Номер справочника системы:</label><br>
          <input id="systemId" name="systemId" type="number" required>
        </p>
        <p>
          <label for="description">Описание (10–500 символов):</label><br>
          <textarea id="description" name="description" rows="4" required></textarea>
        </p>
        <button type="submit">Создать</button>
      </form>
    </main>

    <!-- ЭКРАН 3: ВХОД -->
    <main v-if="screen === 'login'">
      <h2>Вход в систему</h2>
      <form @submit.prevent>
        <p>
          <label for="login">Логин:</label><br>
          <input id="login" name="login" type="text" required>
        </p>
        <p>
          <label for="password">Пароль:</label><br>
          <input id="password" name="password" type="password" required>
        </p>
        <button type="submit">Войти</button>
      </form>
    </main>
    
  </div>
</template>

<style scoped>
/* визуал */
header {
  margin-bottom: 20px;
}
button {
  margin-right: 10px;
  padding: 5px 10px;
}
</style>