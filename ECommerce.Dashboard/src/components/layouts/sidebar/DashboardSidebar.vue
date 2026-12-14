<script setup lang="ts">
import { Icon } from '@iconify/vue'
import { useRoute, useRouter } from 'vue-router'

import logo from '@/assets/images/common/logo.webp'

const route = useRoute()
const router = useRouter()

// 臨時修改成黑色
document.documentElement.classList.add('dark')
</script>

<template>
  <div class="layout-sidebar">
    <div class="menu-left menu-left-design menu-left-open">
      <div class="header" @click="router.push('/')">
        <div class="logo flex-cc" style="width: 36px; height: 36px">
          <img :src="logo" alt="Logo" />
        </div>

        <p>控制後臺</p>
      </div>

      <ElScrollbar style="height: calc(100vh - 60px)">
        <ElMenu
          class="el-menu-dark"
          :router="true"
          :default-active="route.path"
          :default-openeds="['products']"
          background-color="var(--default-box-color)"
          text-color="#babbdb"
        >
          <ElMenuItem index="/">
            <div class="menu-icon flex-cc">
              <Icon icon="ri:dashboard-3-line" class="art-svg-icon inline" />
            </div>
            <template #title>
              <span class="menu-name">控制台</span>
            </template>
          </ElMenuItem>

          <!-- 類別管理 -->
          <ElSubMenu index="categories">
            <template #title>
              <div class="menu-icon flex-cc">
                <Icon icon="ep:collection" class="art-svg-icon inline" />
              </div>

              <span class="menu-name">類別管理</span>
            </template>

            <ElMenuItem index="/categoryList">類別列表</ElMenuItem>
            <ElMenuItem index="/categoryCreate">新增類別</ElMenuItem>
          </ElSubMenu>

          <!-- 商品管理 -->
          <ElSubMenu index="products">
            <template #title>
              <div class="menu-icon flex-cc">
                <Icon icon="ri:shopping-bag-3-line" class="art-svg-icon inline" />
              </div>

              <span class="menu-name">商品管理</span>
            </template>

            <ElMenuItem index="/productList">商品列表</ElMenuItem>
            <ElMenuItem index="/productCreate">新增商品</ElMenuItem>
          </ElSubMenu>
        </ElMenu>
      </ElScrollbar>
    </div>
  </div>
</template>

<style scoped>
.layout-sidebar {
  width: 230px;
  height: 100vh;
  flex-shrink: 0;
  border-right: 1px solid var(--art-card-border);
  background: var(--default-box-color);
}

.menu-left {
  width: 100%;
}

.header {
  display: flex;
  height: 60px;
  align-items: center;
  gap: 10px;
  padding: 0 18px;
  cursor: pointer;
}

.header p {
  margin: 0;
  color: var(--art-gray-900);
  font-size: 18px;
}

.menu-icon {
  display: flex;
  width: 20px;
  align-items: center;
  justify-content: center;
  margin-right: 8px;
  font-size: 20px;
}

.menu-name {
  overflow: hidden;
  text-overflow: ellipsis;
  white-space: nowrap;
  font-size: 14px;
}

/* 以下選到 Element Plus 在元件內產生的元素 */
:deep(.el-menu) {
  width: 100%;
  border-right: 0;
}

:deep(.el-menu-item),
:deep(.el-sub-menu__title) {
  width: calc(100% - 16px);
  height: 42px;
  margin: 4px 8px;
  border-radius: 6px;
  line-height: 42px;
}

:deep(.el-menu-item:not(.is-active):hover),
:deep(.el-sub-menu__title:hover) {
  background-color: #0f1015 !important;
}

:deep(.el-menu-item.is-active) {
  background-color: #27282d;
  color: var(--theme-color) !important;
}

:deep(.el-menu-item.is-active .art-svg-icon),
:deep(.el-menu-item.is-active .menu-name) {
  color: var(--theme-color) !important;
}
</style>
