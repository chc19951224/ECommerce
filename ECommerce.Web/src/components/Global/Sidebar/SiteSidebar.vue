<script setup lang="ts">
import { useSidebarStore } from '@/stores/SidebarStore'

const sidebarStore = useSidebarStore()
</script>

<template>
  <menu :class="['sidebar', sidebarStore.IsSidebarOn ? 'hide-sidebar' : '']">
    <button
      aria-label="sidebar"
      type="button"
      class="sidebar-hide-btn"
      @click="sidebarStore.setSidebarOff"
    >
      <i class="bi bi-x bold-icon"></i>
    </button>

    <!-- <section class="sidebar-cnt">
      <div class="cat-title fs-4 text-uppercase fw-bold ls-1h">All Categories</div>
      <ul class="cat-list">
        <li v-for="(category, idx) in categories" :key="idx" @click="setSidebarOff">
          <router-link :to="`/category/${category.slug}`" class="cat-list-link text-capitalize">
            {{ category.name.replace('-', '') }}
          </router-link>
        </li>
      </ul>
    </section> -->
  </menu>
</template>

<style lang="scss" scoped>
@use './SiteSidebar.scss';
</style>
