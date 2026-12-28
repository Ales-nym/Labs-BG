<script setup>
</script>

<template>
  <header>
    <router-link to="/">Список</router-link> |
    <router-link to="/new">Создать</router-link> |
    <router-link to="/login">Вход</router-link>
  </header>
  <router-view />
</template>

<style scoped>
header {
  margin-bottom: 20px;
}
</style>