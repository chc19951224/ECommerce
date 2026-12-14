<script setup lang="ts">
import loadingIcon from '@/assets/images/loader.gif'
</script>

<template>
  <div class="container">
    <div class="loader d-flex justify-content-center align-items-center">
      <img :src="loadingIcon" alt="正在加載中..." />
    </div>
  </div>
</template>

<style scoped lang="scss">
@use './SiteLoader.scss';
</style>
