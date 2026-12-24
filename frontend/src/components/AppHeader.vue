<template>
  <header class="topbar">
    <router-link to="/" class="brand">
      <span class="brand-mark">К</span>

      <span class="brand-text">
        <strong>Кинопоиск</strong>
        <small>Анализ рекламных кампаний</small>
      </span>
    </router-link>

    <nav class="main-nav">
      <router-link to="/">Список заявок</router-link>
      <router-link to="/new">Создать заявку</router-link>
      <router-link to="/login">Вход</router-link>
    </nav>
  </header>
</template>