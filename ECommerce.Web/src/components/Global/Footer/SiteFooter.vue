<script setup lang="ts"></script>

<template>
  <footer class="footer bg-orange">
    <div class="container py-4 text-center">
      <div class="d-flex align-items-center justify-content-center text-white fw-light fs-6">
        <RouterLink to="/" class="text-uppercase">隱私政策</RouterLink>

        <div class="vert-line"></div>

        <RouterLink to="/" class="text-uppercase">服務條款</RouterLink>

        <div class="vert-line"></div>

        <RouterLink to="/" class="text-uppercase">關於 EShopping</RouterLink>
      </div>
      <span class="text-white d-block copyright-text text-manrope fs-6 fw-light">
        &copy; 2026 EShopping. 版權所有.
      </span>
    </div>
  </footer>
</template>

<style scoped lang="scss">
@use './SiteFooter.scss';
</style>
