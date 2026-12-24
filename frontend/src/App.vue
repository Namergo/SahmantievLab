<script setup>
import AppHeader from './components/AppHeader.vue'
</script>

<template>
  <div class="app-shell">
    <AppHeader />

    <main class="page-content">
      <router-view />
    </main>

    <footer class="app-footer">
      Учебный проект · ООО «Кинопоиск» · Анализ рекламных кампаний
    </footer>
  </div>
</template>