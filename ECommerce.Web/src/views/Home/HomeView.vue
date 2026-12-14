<script setup lang="ts">
// ============================== 匯入 ==============================

// A. 套件
import { onMounted } from 'vue'
import { storeToRefs } from 'pinia'

// B. 組件
import SiteLoader from '@/components/Global/Loader/SiteLoader.vue'
import CarouselSlider from '@/components/Home/Carousel/CarouselSlider.vue'
import ProductCard from '@/components/Product/ProductCard.vue'

// C. 存儲庫
import { useProductStore } from '@/stores/ProductStore'

// D. 工具類
import { RequestStatus } from '@/utils/RequestStatus'

// ============================== 核心 ==============================

//#region -------------------- A. 讀存儲庫 --------------------
const productStore = useProductStore()
const { listProducts, productStoreStatus } = storeToRefs(productStore)
//#endregion

//#region -------------------- . 生命周期 --------------------
onMounted(async () => {
  await productStore.fetchAllProducts()
})
//#endregion
</script>

<template>
  <main>
    <!-- A. 輪播圖 -->
    <section class="slider-wrapper">
      <CarouselSlider />
    </section>

    <!-- B. 商品展示 -->
    <section class="main-content bg-whitesmoke">
      <div class="container">
        <article class="categories py-5">
          <!-- a1 熱門商品 -->
          <section class="categories-item">
            <aside class="title-md">
              <h3>瀏覽商品</h3>
            </aside>

            <SiteLoader v-if="productStoreStatus === RequestStatus.LOADING" />

            <ProductCard v-else-if="listProducts.length > 0" :products="listProducts" />

            <p v-else>目前沒有商品</p>
          </section>

          <!-- a2 商品列表 -->
          <!-- <section
            class="categories-item"
            v-for="(products, index) in categoryProducts"
            :key="categories[index]?.slug"
          >
            <aside class="title-md">
              <h3>{{ categories[index]?.name }}</h3>
            </aside>
            <Loader v-if="productStatus === STATUS.LOADING" />
            <ProductList v-else :products="products" />
          </section> -->
        </article>
      </div>
    </section>
  </main>
</template>

<style lang="scss" scoped>
@use './HomeView.scss';
</style>
