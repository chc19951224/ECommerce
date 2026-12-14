<script setup lang="ts">
import DashboardHeader from '@/components/layouts/header/DashboardHeader.vue'
import DashboardSidebar from '@/components/layouts/sidebar/DashboardSidebar.vue'
</script>

<template>
  <div class="app-layout">
    <!-- 菜單 -->
    <aside id="app-sidebar">
      <DashboardSidebar />
    </aside>

    <main id="app-main">
      <!-- 導航欄 -->
      <div id="app-header">
        <DashboardHeader />
      </div>

      <!-- 内容 -->
      <div id="app-content">
        <RouterView />
      </div>
    </main>
  </div>
</template>

<style lang="scss" scoped>
@use './style.scss';
</style>
