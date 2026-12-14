<script setup lang="ts">
import { computed, onMounted } from 'vue'
import { storeToRefs } from 'pinia'

import { RequestStatus } from '@/utils/RequestStatus'

import { useProductStore } from '@/stores/productStore'

const productStore = useProductStore()
const { listProduct, productStatus } = storeToRefs(productStore)

// 計算商品數量
const productCount = computed(() => listProduct.value.length)

// 計算庫存商品件數
const totalStock = computed(() =>
  listProduct.value.reduce((total, product) => total + product.stock, 0),
)

// 計算低庫存商品
const lowStockProducts = computed(() => listProduct.value.filter((product) => product.stock <= 5))

// 計算商品預覽
const previewProducts = computed(() => listProduct.value.slice(0, 5))

onMounted(() => {
  void productStore.fetchAllProducts()
})
</script>

<template>
  <div class="dashboard-page">
    <div class="page-heading">
      <div>
        <p class="eyebrow">STORE OVERVIEW</p>
        <h1>控制台</h1>
        <p class="description">查看商品概況，快速進入管理頁面。</p>
      </div>
    </div>

    <!-- 讀取數據 -->
    <ElSkeleton
      v-if="productStatus === RequestStatus.IDLE || productStatus === RequestStatus.LOADING"
      :rows="6"
      animated
    />

    <!-- 查無數據 -->
    <ElAlert
      v-if="productStatus === RequestStatus.FAILED"
      title="商品資料載入失敗"
      type="error"
      :closable="false"
      show-icon
    />

    <!-- 返回數據 -->
    <ElRow v-if="productStatus === RequestStatus.SUCCEEDED" :gutter="16" class="dashboard-row">
      <ElCol :xs="24" :sm="8">
        <ElCard shadow="never" class="dashboard-card stat-card">
          <span class="stat-label">商品總數</span>
          <strong class="stat-value">{{ productCount }}</strong>
          <span class="stat-hint">目前建立的商品</span>
        </ElCard>
      </ElCol>

      <ElCol :xs="24" :sm="8">
        <ElCard shadow="never" class="dashboard-card stat-card">
          <span class="stat-label">庫存總件數</span>
          <strong class="stat-value">{{ totalStock }}</strong>
          <span class="stat-hint">所有商品庫存相加</span>
        </ElCard>
      </ElCol>

      <ElCol :xs="24" :sm="8">
        <ElCard shadow="never" class="dashboard-card">
          <span class="stat-label">低庫存提醒</span>
          <p class="stat-hint">庫存 5 件以下的商品</p>

          <p v-if="lowStockProducts.length === 0" class="stock-empty">目前沒有低庫存商品</p>

          <div v-for="product in lowStockProducts.slice(0, 3)" :key="product.id" class="stock-row">
            <strong>{{ product.name }}</strong>
            <span>{{ product.stock === 0 ? '缺貨' : `${product.stock} 件` }}</span>
          </div>

          <p v-if="lowStockProducts.length > 3" class="stat-hint">
            另外還有 {{ lowStockProducts.length - 3 }} 種商品
          </p>
        </ElCard>
      </ElCol>
    </ElRow>

    <ElRow v-if="productStatus === RequestStatus.SUCCEEDED" :gutter="16" class="dashboard-row">
      <ElCol :xs="24" :lg="16">
        <ElCard shadow="never" class="dashboard-card">
          <div class="card-heading">
            <div>
              <h2>商品預覽</h2>
              <p>目前的商品及庫存狀態</p>
            </div>

            <RouterLink to="/productList" class="text-link"> 查看全部 → </RouterLink>
          </div>

          <div v-if="listProduct.length === 0" class="empty-message">目前還沒有商品。</div>

          <div v-for="product in previewProducts" :key="product.id" class="product-row">
            <div>
              <strong>{{ product.name }}</strong>
              <p>{{ product.categoryName }} · 庫存 {{ product.stock }} 件</p>
            </div>

            <span>NT$ {{ product.price.toLocaleString('zh-TW') }}</span>
          </div>
        </ElCard>
      </ElCol>

      <ElCol :xs="24" :lg="8">
        <ElCard shadow="never" class="dashboard-card">
          <div class="card-heading">
            <div>
              <h2>快速操作</h2>
              <p>從這裡繼續管理商店</p>
            </div>
          </div>

          <RouterLink to="/categoryList" class="quick-link">
            <span>查看分類列表</span>
            <span>→</span>
          </RouterLink>

          <RouterLink to="/productList" class="quick-link">
            <span>查看商品列表</span>
            <span>→</span>
          </RouterLink>
        </ElCard>
      </ElCol>
    </ElRow>
  </div>
</template>

<style scoped>
.dashboard-page {
  box-sizing: border-box;
  width: 100%;
  padding: 24px 28px;
  color: var(--art-gray-900);
}

.page-heading,
.card-heading {
  display: flex;
  align-items: center;
  justify-content: space-between;
  gap: 16px;
}

.page-heading {
  margin-bottom: 24px;
}

.page-heading h1 {
  margin: 6px 0;
  font-size: 30px;
}

.eyebrow {
  color: #8494e9;
  font-size: 11px;
  font-weight: 700;
  letter-spacing: 0.15em;
}

.description,
.card-heading p,
.stat-label,
.stat-hint,
.product-row p {
  color: var(--art-gray-600);
}

.create-link {
  padding: 10px 16px;
  border-radius: 8px;
  background: #5d76e4;
  color: white;
  text-decoration: none;
  white-space: nowrap;
}

.dashboard-row {
  row-gap: 16px;
  margin-bottom: 16px;
}

.dashboard-card {
  height: 100%;
  border-color: var(--default-border);
  background: var(--default-box-color);
}

.stat-label,
.stat-value,
.stat-hint {
  display: block;
}

.stat-value {
  margin: 12px 0;
  font-size: 30px;
}

.stat-hint,
.card-heading p,
.product-row p {
  font-size: 12px;
}

.card-heading {
  margin-bottom: 16px;
}

.card-heading h2 {
  margin: 0;
  font-size: 18px;
}

.card-heading p,
.product-row p {
  margin: 5px 0 0;
}

.text-link {
  color: #8494e9;
  text-decoration: none;
  white-space: nowrap;
}

.product-row,
.quick-link {
  display: flex;
  align-items: center;
  justify-content: space-between;
  gap: 12px;
  padding: 14px 0;
  border-top: 1px solid var(--default-border);
}

.product-row strong {
  font-size: 14px;
}

.product-row > span {
  white-space: nowrap;
}

.quick-link {
  color: var(--art-gray-900);
  text-decoration: none;
}

.quick-link:hover {
  color: #8494e9;
}

.empty-message {
  padding: 30px 0;
  color: var(--art-gray-600);
  text-align: center;
}

.stock-row {
  display: flex;
  align-items: center;
  justify-content: space-between;
  gap: 12px;
  margin-top: 12px;
}

.stock-row strong {
  min-width: 0;
  overflow: hidden;
  text-overflow: ellipsis;
  white-space: nowrap;
  font-size: 14px;
}

.stock-row span {
  flex-shrink: 0;
  color: var(--el-color-warning);
  font-size: 13px;
}

.stock-empty {
  margin-top: 12px;
  color: var(--art-gray-600);
  font-size: 14px;
}

@media (max-width: 640px) {
  .page-heading {
    align-items: flex-start;
    flex-direction: column;
  }
}
</style>
