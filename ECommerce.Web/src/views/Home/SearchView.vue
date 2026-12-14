<script setup lang="ts">
import { onMounted } from 'vue'

import { useRoute } from 'vue-router'
import { useSearchStore } from '@/stores/SearchStore'

import { ProcessStatus } from '@/utils/ProcessStatus'

const route = useRoute()
const searchStore = useSearchStore()

/// = = = = = = = = = = 生命周期 = = = = = = = = = =
onMounted(() => {
  // const id = Number(route.params.id)
  // searchStore.searchSingleProduct(id)
})
</script>

<template>
  <main>
    <section class="search-content bg-whitesmoke">
      <div class="container">
        <article class="py-5">
          <aside class="title-md">
            <h3>搜索商品結果：</h3>
          </aside>

          <br />

          <!-- 搜索結果 -->
          <!-- 1. 加載中 -->
          <Loader v-if="searchStore.searchStatus === ProcessStatus.PROCESSING" />

          <!-- 2. 有資料 -->
          <section v-else-if="searchStore.searchProduct !== null">
            <ProductList :products="searchStore.searchProduct" />
          </section>

          <!-- 3. 無資料 -->
          <section v-else class="fw-5 text-danger py-5" style="min-height: 70vh">
            <h3>沒有找到符合條件的商品。</h3>
          </section>
        </article>
      </div>
    </section>
  </main>
</template>

<style lang="scss" scoped>
@use '@/assets/styles/views/Search.scss';
</style>
