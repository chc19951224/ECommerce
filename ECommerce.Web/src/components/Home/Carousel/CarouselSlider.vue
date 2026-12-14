<script setup lang="ts">
// ============================== 匯入 ==============================
// A. 套件
import { computed } from 'vue'
import { storeToRefs } from 'pinia'

// B. 存儲庫
import { useProductStore } from '@/stores/ProductStore'

// ============================== 核心 ==============================

// #region -------------------- A. 讀存儲庫 --------------------
const productStore = useProductStore()
const { listProducts } = storeToRefs(productStore)
// #endregion

// 輪播圖集
const carouselImages = computed(() => listProducts.value.map((product) => product.imagePaths[0]))
</script>

<template>
  <article id="productCarousel" class="carousel slide container slider" data-bs-ride="carousel">
    <!-- 輪播圖 -->
    <div class="carousel-inner">
      <figure
        v-for="(image, index) in carouselImages"
        :key="index"
        :class="['carousel-item slider-item', { active: index === 0 }]"
        data-bs-interval="2000"
      >
        <img :src="`/api/product/download/${image}`" class="d-block" alt="商品輪播圖集" />
      </figure>
    </div>

    <!-- 前一張圖片 -->
    <button
      class="carousel-control-prev"
      type="button"
      data-bs-target="#productCarousel"
      data-bs-slide="prev"
      aria-label="上一張"
    >
      <span class="carousel-control-prev-icon" aria-hidden="true"></span>
    </button>

    <!-- 後一張圖 -->
    <button
      class="carousel-control-next"
      type="button"
      data-bs-target="#productCarousel"
      data-bs-slide="next"
      aria-label="下一張"
    >
      <span class="carousel-control-next-icon" aria-hidden="true"></span>
    </button>
  </article>
</template>

<style lang="scss" scoped>
@use './CarouselSlider.scss';
</style>
