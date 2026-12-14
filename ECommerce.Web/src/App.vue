<script setup lang="ts">
import SiteHeader from '@/components/Global/Header/SiteHeader.vue'
import SiteSidebar from '@/components/Global/Sidebar/SiteSidebar.vue'
import SiteFooter from '@/components/Global/Footer/SiteFooter.vue'
</script>

<template>
  <SiteHeader />
  <SiteSidebar />
  <router-view />
  <SiteFooter />
</template>
