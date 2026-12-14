<script setup lang="ts">
import { computed } from 'vue'
import { useRoute } from 'vue-router'
import { Icon } from '@iconify/vue'

import UserMenu from './UserMenu.vue'

const route = useRoute()

const breadcrumbMap: Record<string, { section: string; page: string }> = {
  '/': { section: '控制台', page: '首頁' },
  '/categoryList': { section: '分類管理', page: '分類列表' },
  '/categoryCreate': { section: '分類管理', page: '新增分類' },
  '/productList': { section: '商品管理', page: '商品列表' },
  '/productCreate': { section: '商品管理', page: '新增商品' },
}

const breadcrumb = computed(
  () => breadcrumbMap[route.path] ?? { section: '控制台', page: '未知頁面' },
)

function refreshPage() {
  window.location.reload()
}
</script>

<template>
  <header class="dashboard-header flex h-15 items-center justify-between gap-4 px-5">
    <!-- 左側：重新整理與麵包屑 -->
    <div class="flex min-w-0 items-center gap-4">
      <button
        type="button"
        class="refresh-button"
        aria-label="重新整理頁面"
        title="重新整理頁面"
        @click="refreshPage"
      >
        <Icon icon="ri:refresh-line" class="text-lg" />
      </button>

      <nav aria-label="麵包屑" class="flex min-w-0 items-center gap-2 text-sm text-g-700">
        <span class="truncate">{{ breadcrumb.section }}</span>

        <span aria-hidden="true" class="opacity-50">/</span>

        <span aria-current="page" class="truncate font-medium text-g-800">
          {{ breadcrumb.page }}
        </span>
      </nav>
    </div>

    <!-- 右側：前臺入口與使用者選單 -->
    <div class="flex shrink-0 items-center gap-3">
      <ElButton tag="a" href="http://localhost:3000/" class="storefront-link" round>
        <span class="inline-flex items-center gap-2">
          <Icon icon="ri:store-3-line" class="text-base" />
          <span>檢視商店</span>
        </span>
      </ElButton>

      <UserMenu />
    </div>
  </header>
</template>
