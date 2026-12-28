<script setup>
import AppHeader from './components/AppHeader.vue'
</script>

<template>
  <AppHeader />
  <router-view />
</template>

<style>
* { box-sizing: border-box; }
body {
  margin: 0;
  font-family: system-ui, -apple-system, 'Segoe UI', Roboto, sans-serif;
  background: #f5f7fb;
  color: #1f2937;
}
main {
  max-width: 960px;
  margin: 2rem auto;
  padding: 0 1rem;
}
h1, h2 { margin-top: 0; }
button {
  cursor: pointer;
  border: none;
  border-radius: 6px;
  padding: .55rem 1.1rem;
  background: #2563eb;
  color: #fff;
  font-size: .95rem;
}
button:hover { background: #1d4ed8; }
button:disabled { background: #93c5fd; cursor: not-allowed; }
input, textarea {
  width: 100%;
  padding: .55rem .7rem;
  border: 1px solid #d1d5db;
  border-radius: 6px;
  font: inherit;
  background: #fff;
}
input:focus, textarea:focus {
  outline: 2px solid #93c5fd;
  border-color: #2563eb;
}
label { font-weight: 600; font-size: .9rem; }
p { margin: .8rem 0; }
</style>