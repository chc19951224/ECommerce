<script setup lang="ts">
// ============================== 匯入 ==============================

// A. 套件
import { computed, onMounted, ref } from 'vue'
import { storeToRefs } from 'pinia'

// B. 存儲庫
import { useCategoryStore } from '@/stores/categoryStore'

// ============================== 核心 ==============================

// #region -------------------- A. 讀存儲庫 --------------------
const categoryStore = useCategoryStore()
const { listCategory } = storeToRefs(categoryStore)
// #endregion

// #region -------------------- B. 表格查詢 --------------------
// 查詢關鍵字
const search = ref('')

// 查詢結果
const searchResult = computed(() => {
  const keywords = search.value.toLowerCase()

  return listCategory.value.filter(
    // 過濾 name, description
    (category) =>
      category.name.toLowerCase().includes(keywords) ||
      category.description.toLowerCase().includes(keywords),
  )
})
// #endregion

// ============================== 挂載 ==============================

onMounted(async () => {
  await categoryStore.fetchAllCategories()
})
</script>

<template>
  <div class="category-page">
    <!-- A1 頁面標題 -->
    <div class="page-heading">
      <div>
        <p class="eyebrow">CATEGORY MANAGEMENT</p>
        <h1>分類列表</h1>
        <p class="description">管理商品分類與分類圖片。</p>
      </div>

      <!-- 跳轉按鈕 -->
      <RouterLink class="create-link" to="/categoryCreate"> ＋ 新增分類 </RouterLink>
    </div>

    <!-- B1 統計面板 -->
    <div class="summary">
      <ElCard shadow="never">
        <span>分類總數</span>
        <strong>{{ listCategory.length }}</strong>
      </ElCard>

      <ElCard shadow="never">
        <span>目前符合搜尋</span>
        <strong>{{ searchResult.length }}</strong>
      </ElCard>
    </div>

    <!-- C1 卡片 -->
    <ElCard shadow="never" class="table-card">
      <!-- a1 查詢輸入框 -->
      <div class="table-heading">
        <h2>所有分類</h2>

        <ElInput
          v-model="search"
          placeholder="搜尋分類名稱或相關描述"
          clearable
          class="search-input"
        />
      </div>

      <!-- b1 表格數據 -->
      <ElTable :data="searchResult" empty-text="找不到符合條件的分類">
        <!-- 01 分類編號 -->
        <ElTableColumn label="編號" prop="id" width="120" />

        <!-- 02 分類圖片 -->
        <ElTableColumn label="圖片" min-width="120">
          <template #default="{ row }">
            <ElImage
              :src="`/api/category/download/${row.imagePath}`"
              fit="cover"
              style="width: 64px; height: 64px"
            />
          </template>
        </ElTableColumn>

        <!-- 03 分類名稱 -->
        <ElTableColumn label="名稱" prop="name" min-width="120" />

        <!-- 04 分類描述 -->
        <ElTableColumn label="描述" prop="description" min-width="250">
          <template #default="{ row }">
            <span>{{ row.description }}</span>
          </template>
        </ElTableColumn>
      </ElTable>
    </ElCard>
  </div>
</template>

<style scoped>
.category-page {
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
  margin-bottom: 24px;
}

.eyebrow {
  color: 8494e9;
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
  grid-template-columns: repeat(2, minmax(0, 1fr));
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

.image-path {
  color: var(--art-gray-600);
  font-size: 12px;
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
}
</style>
