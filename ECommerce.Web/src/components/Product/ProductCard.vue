<script setup lang="ts">
// ============================== 匯入 ==============================

// A. 套件

// B. 資料結構
import type { ProductDto } from '@/types/ProductDto'

// ============================== 核心 ==============================

// #region -------------------- A. 承接資料 --------------------
const props = defineProps<{ products: ProductDto[] }>()
// #endregion

const discountPercentage = 0.3
</script>

<template>
  <section class="product-cards">
    <RouterLink
      v-for="product in props.products"
      :key="product.id"
      :to="`/product/${product.id}`"
      class="product-item"
    >
      <span class="category">{{ product.categoryName }}</span>

      <figure class="product-item-img">
        <img
          v-if="product.imagePaths?.[0]"
          :src="`/api/product/download/${product.imagePaths[0]}`"
          :alt="product.name"
        />
        <span v-else class="image-placeholder">暫無圖片</span>
      </figure>

      <div class="product-item-info">
        <span class="brand">{{ product.brand }}</span>
        <h3 class="title">{{ product.name }}</h3>

        <div class="price">
          <strong class="new-price">
            NT$ {{ Math.round(product.price * (1 - discountPercentage)).toLocaleString('zh-TW') }}
          </strong>
          <del class="old-price">NT$ {{ product.price.toLocaleString('zh-TW') }}</del>
          <span class="discount">{{ discountPercentage * 100 }}% OFF</span>
        </div>
      </div>
    </RouterLink>
  </section>
</template>

<style lang="scss" scoped>
@use './ProductCard.scss';
</style>
