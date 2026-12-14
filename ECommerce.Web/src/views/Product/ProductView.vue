<script setup lang="ts">
// ============================== 匯入 ==============================
// A. 套件
import { onMounted } from 'vue'
import { useRoute } from 'vue-router'
import { storeToRefs } from 'pinia'

// B. 組件
import SiteLoader from '@/components/Global/Loader/SiteLoader.vue'

// C. 工具
import { useProductStore } from '@/stores/ProductStore'
import { RequestStatus } from '@/utils/RequestStatus'

// ============================== 核心 ==============================

//#region -------------------- A. 讀存儲庫 --------------------
const productStore = useProductStore()
const { singleProduct: product, productStoreStatus } = storeToRefs(productStore)

//#endregion

// 從網址路徑讀取商品序號
const route = useRoute()
const requestProductId = route.params.id as string

//#region -------------------- A. 讀存儲庫 --------------------
onMounted(async () => await productStore.fetchSingleProduct(requestProductId))
//#endregion
</script>

<template>
  <main class="py-5 bg-whitesmoke">
    <SiteLoader v-if="productStoreStatus === RequestStatus.LOADING" />

    <section v-else-if="product" class="product-single">
      <div class="container">
        <article class="product-single-content bg-white grid">
          <!-- A1. 左區域 -->
          <section class="product-single-l">
            <article class="product-img">
              <!-- a1. 商品聚焦圖片 -->
              <figure class="product-img-zoom">
                <img
                  :src="`/api/product/download/${product?.imagePaths[0]}`"
                  :alt="product?.name"
                  class="img-cover"
                />
              </figure>

              <!-- a2. 商品附加圖片 -->
              <section class="product-img-thumbs d-flex align-items-center my-2">
                <figure class="thumb-item">
                  <img
                    :src="`/api/product/download/${product?.imagePaths[0]}`"
                    :alt="product?.name"
                    class="img-cover"
                  />
                </figure>
              </section>
            </article>
          </section>

          <!-- B. 右區域 -->
          <section class="product-single-r">
            <article class="product-details font-manrope">
              <!-- b1. 商品名稱 -->
              <h3 class="title fs-1 fw-medium">{{ product?.name }}</h3>

              <!-- b2. 商品描述 -->
              <p class="para fw-normal fs-6">{{ product?.description }}</p>

              <aside class="info d-flex align-items-center fs-6">
                <!-- <div class="rating d-flex align-items-center">
                  <h6 class="text-orange fw-medium">評價：</h6>
                  <span class="mx-1">{{ product?.rating }}</span>
                </div> -->

                <!-- <div class="vert-line"></div> -->

                <!-- b3. 商品品牌 -->
                <div class="brand d-flex align-items-center">
                  <h6 class="text-orange fw-medium">商品品牌：</h6>
                  <span class="mx-1">{{ product?.brand }}</span>
                </div>

                <div class="vert-line"></div>

                <!-- b4. 商品所屬分類 -->
                <div class="brand d-flex align-items-center">
                  <h6 class="text-orange fw-medium">所屬分類：</h6>
                  <span class="mx-1 text-capitalize">
                    {{ product?.categoryName }}
                  </span>
                </div>
              </aside>

              <aside class="price">
                <!-- b5. 商品描述 -->
                <div class="d-flex align-items-center">
                  <p class="old-price text-gray">{{ product?.price }} NTD</p>
                  <p class="fs-6 mx-2 text-dark">含稅價格</p>
                </div>

                <div class="d-flex align-items-center my-1">
                  <!-- b6. 商品折扣 -->
                  <p class="new-price fw-normal font-poppins fs-1 text-orange">
                    {{ (product!.price * 0.3).toFixed(1) }}NTD
                  </p>

                  <!-- b7. 商品折扣比例 -->
                  <p class="discount bg-orange fs-6 text-white fw-normal font-poppins">
                    {{ (1 - 0.3) * 100 }}% OFF
                  </p>
                </div>
              </aside>

              <!-- 商品庫存 -->
              <aside class="stock my-4">
                <span class="stock-label">庫存：</span>
                <span class="stock-badge" :class="{ 'is-out': product!.stock <= 0 }">
                  {{ product!.stock > 0 ? `尚有 ${product?.stock} 件` : '已售完' }}
                </span>
              </aside>

              <!-- 購買操作 -->
              <aside class="btns">
                <button type="button" class="add-to-cart-btn btn" :disabled="product!.stock <= 0">
                  <i class="bi bi-cart-fill"></i>
                  <span class="btn-text mx-2">添加購物車</span>
                </button>

                <button type="button" class="buy-now btn mx-3" :disabled="product!.stock <= 0">
                  <span class="btn-text">立刻購買</span>
                </button>
              </aside>
            </article>
          </section>
        </article>
      </div>
    </section>

    <p v-else class="text-center py-5">目前無法顯示此商品</p>
  </main>

  <!-- <CartMessage v-if="cartMessageStatus" /> -->
</template>

<style lang="scss" scoped>
@use '@/assets/styles/views/ProductSingle.scss';
</style>
