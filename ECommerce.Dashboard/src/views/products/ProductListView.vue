<script setup lang="ts">
// ============================== 匯入 ==============================

// A. 套件
import { onMounted, computed, ref } from 'vue'
import { storeToRefs } from 'pinia'

// B. 存儲庫
import { useProductStore } from '@/stores/productStore'

// ============================== 核心 ==============================

// #region -------------------- A. 讀存儲庫 --------------------
const productStore = useProductStore()
const { listProduct } = storeToRefs(productStore)
// #endregion

// #region -------------------- B. 表格查詢 --------------------
// 查詢關鍵字
const search = ref('')

// 查詢結果
const searchResult = computed(() => {
  const keywords = search.value.toLowerCase()

  // 過濾 品牌|名稱|價格|庫存
  return listProduct.value.filter(
    (product) =>
      product.brand.toLocaleLowerCase().includes(keywords) ||
      product.name.toLowerCase().includes(keywords) ||
      product.price.toString().includes(keywords) ||
      product.stock.toString().includes(keywords),
  )
})
// #endregion

// #region -------------------- C. 編輯窗口 --------------------
// 抽屜彈窗
const editDrawer = ref(false)
const editProductId = ref<number | null>(null)

// 打開抽屜彈窗
function openEditor(productId: number) {
  editProductId.value = productId

  editDrawer.value = true
}

// 目前在抽屜中查看的商品
const editProduct = computed(() =>
  listProduct.value.find((product) => product.id === editProductId.value),
)

// 擁有多圖片的商品
const editImageUrls = computed(() =>
  editProduct.value?.imagePaths?.map((path) => `/api/product/download/${path}`),
)
// #endregion

// #region -------------------- D. 生命周期 --------------------
onMounted(async () => {
  await productStore.fetchAllProducts()
})
// #endregion
</script>

<template>
  <div class="product-page">
    <!-- A1 頁面標題 -->
    <div class="page-heading">
      <div>
        <p class="eyebrow">PRODUCT MANAGEMENT</p>
        <h1>商品列表</h1>
        <p class="description">查看商品圖片、售價與庫存，並管理商品資料。</p>
      </div>

      <!-- 跳轉按鈕 -->
      <RouterLink class="create-link" to="/productCreate"> ＋ 新增商品 </RouterLink>
    </div>

    <!-- B1 統計面板 -->
    <div class="summary">
      <ElCard shadow="never">
        <span>商品總數</span>
        <strong>{{ listProduct.length }}</strong>
      </ElCard>
    </div>

    <!-- C1 卡片 -->
    <ElCard shadow="never" class="table-card">
      <!-- a1 查詢輸入框 -->
      <div class="table-heading">
        <h2>所有商品</h2>

        <ElInput v-model="search" placeholder="搜尋商品名稱" clearable class="search-input" />
      </div>

      <!-- b1 表格數據 -->
      <ElTable :data="searchResult" empty-text="找不到符合條件的商品">
        <!-- 01 商品編號 -->
        <ElTableColumn label="編號" prop="id" width="60" />

        <!-- 02 商品所屬分類 -->
        <ElTableColumn label="所屬分類" prop="categoryName" width="120" />

        <!-- 03 商品品牌 -->
        <ElTableColumn label="品牌" prop="brand" width="80" />

        <!-- 04 商品圖片 -->
        <ElTableColumn label="圖片" min-width="100">
          <template #default="{ row }">
            <ElImage
              :src="`/api/product/download/${row.imagePaths[0]}`"
              fit="cover"
              style="width: 64px; height: 64px"
            />
          </template>
        </ElTableColumn>

        <!-- 05 商品名稱 -->
        <ElTableColumn label="商品" min-width="240">
          <template #default="{ row }">
            <div class="product-cell">
              <div class="product-meta">
                <strong>{{ row.name }}</strong>
                <span>{{ row.categoryName }}</span>
              </div>
            </div>
          </template>
        </ElTableColumn>

        <!-- 06 商品價格 -->
        <ElTableColumn label="售價" min-width="80">
          <template #default="{ row }"> NT$ {{ row.price.toLocaleString('zh-TW') }} </template>
        </ElTableColumn>

        <!-- 07 庫存 -->
        <ElTableColumn label="庫存" min-width="80">
          <template #default="{ row }">
            <ElTag v-if="row.stock === 0" type="danger"> 缺貨 </ElTag>

            <ElTag v-else-if="row.stock <= 5" type="warning"> {{ row.stock }} 件 · 低庫存 </ElTag>

            <span v-else>{{ row.stock }} 件</span>
          </template>
        </ElTableColumn>

        <!-- 08 按鈕 -->
        <ElTableColumn label="操作" width="90">
          <template #default="{ row }">
            <ElButton type="primary" link @click="openEditor(row.id)"> 編輯 </ElButton>
          </template>
        </ElTableColumn>
      </ElTable>
    </ElCard>

    <!-- D1 編輯窗口 -->
    <ElDrawer v-model="editDrawer" title="商品詳情與編輯" :size="620">
      <template v-if="editProduct">
        <!-- a1 編輯目標 -->
        <div class="drawer-heading">
          <h2>01 商品資訊</h2>

          <!-- 01 商品名稱 -->
          <h3>{{ editProduct.name }}</h3>

          <!-- 02 商品所屬分類 -->
          <span>{{ editProduct.categoryName }}</span>
        </div>

        <div class="detail-grid">
          <!-- 03 商品價格 -->
          <div>
            <span>售價</span>
            <strong> NT$ {{ editProduct.price.toLocaleString('zh-TW') }} </strong>
          </div>

          <!-- 04 商品庫存 -->
          <div>
            <span>庫存</span>
            <strong>{{ editProduct.stock }} 件</strong>
          </div>
        </div>

        <!-- 05 商品描述 -->
        <section class="drawer-section">
          <h2>02 商品描述</h2>
          <p>{{ editProduct.description || '尚未填寫描述' }}</p>
        </section>

        <!-- 06 商品圖片 -->
        <section class="drawer-section">
          <h2>03 商品圖片</h2>

          <ElImage
            v-for="(url, index) in editImageUrls"
            :key="url"
            :src="url"
            :preview-src-list="editImageUrls"
            :initial-index="index"
            preview-teleported
            fit="contain"
            class="gallery-image"
          />
        </section>
      </template>
    </ElDrawer>
  </div>
</template>

<style scoped>
.product-page {
  box-sizing: border-box;
  width: 100%;
  padding: 24px 28px;
  color: var(--art-gray-900);
}

.page-heading,
.table-heading {
  display: flex;
  align-items: center;
  justify-content: space-between;
  gap: 16px;
}

.page-heading {
  margin-bottom: 24px;
}

.table-heading {
  margin-bottom: 16px;
}

.eyebrow {
  color: #8494e9;
  font-size: 11px;
  font-weight: 700;
  letter-spacing: 0.15em;
}

h1 {
  margin: 6px 0;
  font-size: 30px;
}

h2 {
  margin: 0;
  font-size: 18px;
}

.description,
.summary span {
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

.summary {
  display: grid;
  grid-template-columns: minmax(220px, 280px);
  gap: 16px;
  margin-bottom: 16px;
}

.summary :deep(.el-card),
.table-card {
  border-color: var(--default-border);
  background: var(--default-box-color);
}

.summary span,
.summary strong {
  display: block;
}

.summary strong {
  margin-top: 12px;
  font-size: 28px;
}

.search-input {
  width: 240px;
}

.product-cell {
  display: flex;
  align-items: center;
  gap: 12px;
  min-width: 0;
}

.product-thumb {
  width: 48px;
  height: 48px;
  flex-shrink: 0;
  border-radius: 8px;
  background: var(--default-bg-color);
}

.thumb-placeholder {
  display: grid;
  place-items: center;
  color: var(--art-gray-600);
  font-size: 11px;
}

.product-meta {
  min-width: 0;
}

.product-meta strong,
.product-meta span {
  display: block;
}

.product-meta strong {
  overflow: hidden;
  text-overflow: ellipsis;
  white-space: nowrap;
}

.product-meta span,
.drawer-heading span,
.detail-grid span,
.drawer-section p {
  color: var(--art-gray-600);
  font-size: 12px;
}

.drawer-heading h2 {
  margin: 0 0 6px;
}

.detail-grid {
  display: grid;
  grid-template-columns: repeat(2, 1fr);
  gap: 12px;
  margin: 24px 0;
}

.detail-grid > div {
  padding: 16px;
  border: 1px solid var(--default-border);
  border-radius: 8px;
}

.detail-grid strong {
  display: block;
  margin-top: 8px;
}

.drawer-section {
  margin-top: 28px;
}

.drawer-section h3 {
  margin-bottom: 12px;
  font-size: 16px;
}

.drawer-section p {
  line-height: 1.7;
}

.image-grid {
  display: grid;
  grid-template-columns: repeat(auto-fill, 96px);
  gap: 12px;
  margin-top: 12px;
}

.gallery-image {
  width: 96px;
  height: 96px;
  border: 1px solid var(--default-border);
  border-radius: 8px;
  background: #fff;
  overflow: hidden;
  cursor: zoom-in;
}

@media (max-width: 640px) {
  .page-heading,
  .table-heading {
    align-items: flex-start;
    flex-direction: column;
  }

  .search-input {
    width: 100%;
  }

  .image-grid {
    grid-template-columns: repeat(2, minmax(0, 1fr));
  }
}
</style>
