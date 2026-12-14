<script setup lang="ts">
// ============================== 匯入 ==============================

// A. 套件
import { ref, computed, onMounted } from 'vue'

// B. 存儲庫
import { useSidebarStore } from '@/stores/SidebarStore'
import { useCategoryStore } from '@/stores/CategoryStore'

// ============================== 核心 ==============================

//#region -------------------- A. 讀存儲庫 --------------------
const sidebarStore = useSidebarStore()
const categoryStore = useCategoryStore()
const categories = computed(() => categoryStore.listCategories.slice(0, 10))
//#endregion

//#region -------------------- B. 主功能欄 --------------------
// 搜索關鍵字
const keywords = ref('')

// 檢測輸入框輸入的文字
function onKeywordsInput(e: Event) {
  const target = e.target as HTMLInputElement
  keywords.value = target.value
}
//#endregion

//#region -------------------- C. 生命周期 --------------------
onMounted(() => {
  categoryStore.fetchAllCategories()
})
//#endregion
</script>

<template>
  <nav class="navbar d-block">
    <section class="navbar-cnt d-flex align-items-center">
      <aside class="brand-and-toggler d-flex align-items-center gap-1">
        <!-- 左側邊欄按鈕 -->
        <button
          aria-label="sidebar"
          class="sidebar-shown-btn text-white p-2"
          @click="sidebarStore.setSidebarOn"
        >
          <i class="bi bi-list bold-icon"></i>
        </button>

        <!-- 首頁鏈接 -->
        <router-link to="/" class="navbar-brand d-flex align-items-center text-white">
          <span class="navbar-brand-ico">
            <i class="bi bi-bag-dash-fill"></i>
          </span>

          <span class="navbar-brand-txt mx-2">
            <span class="fw-bold">EC</span>
            Shopping
          </span>
        </router-link>
      </aside>

      <aside class="navbar-collapse w-100">
        <article class="navbar-search bg-white">
          <div class="d-flex align-items-center">
            <!-- 文字輸入框 -->
            <input
              type="text"
              class="form-control fs-6"
              placeholder="請在此輸入查詢的商品"
              @change="onKeywordsInput"
            />

            <!-- 搜索頁路由 -->
            <router-link
              aria-label="search"
              :to="keywords ? `/search/product/${keywords}` : ''"
              class="text-white search-btn d-flex align-items-center justify-content-center"
              :class="{ disabled: !keywords }"
            >
              <i class="bi bi-search"></i>
            </router-link>
          </div>
        </article>

        <!-- 商品分類鏈接 -->
        <ul class="navbar-nav d-none d-lg-flex align-items-center fs-5 fw-normal font-manrope">
          <li v-for="category in categories" :key="category.id" class="navbar-item no-wrap">
            <router-link :to="`/cart`" class="navbar-link text-capitalize">
              {{ category.name }}
            </router-link>
          </li>
        </ul>
      </aside>

      <aside class="navbar-cart d-flex align-items-center">
        <router-link to="/cart" class="cart-btn">
          <i class="bi bi-cart"></i>
          <!-- <div class="cart-items-value">{{ itemsCount }}</div>
          <CartModal :carts="carts" /> -->
        </router-link>
      </aside>
    </section>
  </nav>
</template>

<style lang="scss" scoped>
@use './SiteMenubar.scss';
</style>
