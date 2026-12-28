<template>
  <header class="header">
    <nav class="nav">
      <router-link to="/">Список</router-link>
      <router-link to="/new">Создать</router-link>
      <router-link to="/login">Вход</router-link>
    </nav>
  </header>
</template>

<style scoped>
.header {
  background: #1e293b;
  padding: .8rem 0;
}
.nav {
  max-width: 960px;
  margin: 0 auto;
  padding: 0 1rem;
  display: flex;
  gap: 1.2rem;
}
.nav a {
  color: #cbd5e1;
  text-decoration: none;
  font-weight: 600;
}
.nav a.router-link-active {
  color: #fff;
  border-bottom: 2px solid #60a5fa;
  padding-bottom: .15rem;
}
.nav a:hover { color: #fff; }
</style>