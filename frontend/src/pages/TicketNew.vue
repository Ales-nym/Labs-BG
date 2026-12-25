<template>
  <main>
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
</template>