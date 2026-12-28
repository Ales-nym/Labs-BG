<template>
  <main>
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
</template>