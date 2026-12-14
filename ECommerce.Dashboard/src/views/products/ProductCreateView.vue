<script setup lang="ts">
// ============================== 匯入 ==============================
// A. 套件
import { ElMessage, type FormInstance, type FormRules } from 'element-plus'
import { onMounted, onUnmounted, reactive, ref } from 'vue'
import { storeToRefs } from 'pinia'

// B. 存儲庫
import { useCategoryStore } from '@/stores/categoryStore'
import { useProductStore } from '@/stores/productStore'

// C. 資料結構
import type { ProductFormState, CreateProductRequest } from '@/types/product'

// D. 自定義工具
import { RequestStatus } from '@/utils/RequestStatus'

// ============================== 核心 ==============================

// #region -------------------- A. 讀存儲庫 --------------------
const categoryStore = useCategoryStore()
const productStore = useProductStore()
const { listCategory, categoryStatus } = storeToRefs(categoryStore)
// #endregion

// #region -------------------- B. 檔案上傳 --------------------
const uploadedImageFile = ref<HTMLInputElement | null>(null)
const previewImageUrls = ref<string[]>([])

// 清空已加載的預覽圖片
function clearPreviewImages() {
  previewImageUrls.value.forEach((url) => URL.revokeObjectURL(url))
  previewImageUrls.value = []
}

// 上傳圖片與預覽圖片加載事件
function onPreviewImageChange() {
  clearPreviewImages()

  const imageFiles = Array.from(uploadedImageFile.value?.files ?? [])
  previewImageUrls.value = imageFiles.map((imageUrl) => URL.createObjectURL(imageUrl))
}

// #region -------------------- C. 表單提交 --------------------

// 表單提交信號
const isFormSubmitting = ref(false)

// 表單默認值
const form = reactive<ProductFormState>({
  categoryId: 1,
  brand: '',
  name: '',
  description: '',
  price: 0,
  stock: 0,
})

// 表單檢驗
const formRef = ref<FormInstance>()

// 表單規則
const rules: FormRules = {
  categoryId: [
    {
      required: true,
      type: 'number',
      min: 1,
      message: '請選擇商品分類',
      trigger: 'change',
    },
  ],

  brand: [
    {
      required: true,
      whitespace: true,
      message: '請輸入商品品牌',
      trigger: 'blur',
    },
    {
      max: 100,
      message: '商品品牌最多 100 字',
      trigger: 'blur',
    },
  ],

  name: [
    {
      required: true,
      whitespace: true,
      message: '請輸入商品名稱',
      trigger: 'blur',
    },
    {
      max: 100,
      message: '商品名稱最多 100 字',
      trigger: 'blur',
    },
  ],

  description: [
    {
      max: 500,
      message: '商品描述最多 500 字',
      trigger: 'blur',
    },
  ],

  price: [
    {
      required: true,
      type: 'number',
      min: 0,
      max: 999999.9,
      message: '視頻單價需介於 1 至 999,999.9 元',
      trigger: 'change',
    },
  ],

  stock: [
    {
      required: true,
      type: 'integer',
      min: 0,
      message: '庫存必須大於零',
      trigger: 'change',
    },
  ],

  images: [
    {
      required: true,
    },
  ],
}

// 提交表單事件
async function submitForm() {
  // 檢查 1：表單空值
  if (!formRef.value || isFormSubmitting.value) {
    return
  }

  // 檢查 2：表單内容
  const valid = await formRef.value.validate().catch(() => false)
  if (!valid || form.categoryId <= 0) {
    return
  }

  // 檢查 3：上傳圖片
  const imageFiles = Array.from(uploadedImageFile.value?.files ?? [])
  if (imageFiles.length === 0) {
    ElMessage.warning('未選擇任何商品圖片')
    return
  }

  const requestBody: CreateProductRequest = {
    categoryId: form.categoryId,
    brand: form.brand.trim(),
    name: form.name.trim(),
    description: form.description.trim(),
    price: form.price,
    stock: form.stock,
    images: imageFiles,
  }

  isFormSubmitting.value = true

  try {
    await productStore.createSingleProduct(requestBody)
    ElMessage.success('商品添加成功')

    // 清空表單
    formRef.value.resetFields()
    clearUploadedFile()
  } catch (error) {
    ElMessage.error('商品添加失敗，請查看控制臺與網絡')
    console.log(error)
  } finally {
    isFormSubmitting.value = false
  }
}

// 清除選擇的檔案
function clearUploadedFile() {
  if (uploadedImageFile.value) {
    uploadedImageFile.value.value = ''
  }

  clearPreviewImages()
}
// #endregion

// #region -------------------- D. 生命周期 --------------------

onMounted(async () => {
  await categoryStore.fetchAllCategories()
  await productStore.fetchAllProducts()
})

onUnmounted(clearPreviewImages)
</script>

<template>
  <div class="create-page">
    <!-- A1 頁面標題 -->
    <header class="page-header">
      <div>
        <p class="eyebrow">PRODUCT MANAGEMENT / CREATE</p>
        <h1>添加商品</h1>
        <p class="page-description">填寫商品資料，接著將它加入商店。</p>
      </div>
    </header>

    <!-- A2 加載分類 -->
    <div v-if="categoryStatus == RequestStatus.FAILED" class="error-box">
      <span>分類加載失敗</span>

      <ElButton type="danger" link @click="categoryStore.fetchAllCategories()"> 重新讀取 </ElButton>
    </div>

    <!-- B1 表單 -->
    <ElForm
      ref="formRef"
      :model="form"
      :rules="rules"
      label-position="top"
      @submit.prevent="submitForm"
    >
      <div class="form-grid">
        <!-- a1 卡片 1 -->
        <ElCard shadow="never" class="form-card">
          <!-- 卡片標題 -->
          <div class="card-heading">
            <span class="card-number">01</span>

            <div>
              <h2>基本資料</h2>
              <p>讓使用者了解這件商品。</p>
            </div>
          </div>

          <!-- 01 商品分類 -->
          <ElFormItem label="商品所屬分類" prop="categoryId">
            <ElSelect
              v-model="form.categoryId"
              placeholder="請選擇分類"
              :loading="categoryStatus == RequestStatus.LOADING"
              style="width: 100%"
            >
              <!-- 分類選項 -->
              <ElOption
                v-for="category in listCategory"
                :key="category.id"
                :label="`${category.name}`"
                :value="category.id"
              />
            </ElSelect>
          </ElFormItem>

          <!-- 02 商品品牌 -->
          <ElFormItem label="商品品牌" prop="brand">
            <ElInput
              v-model="form.brand"
              placeholder="例如：Calvin Klein"
              :maxlength="100"
              show-word-limit
            />
          </ElFormItem>

          <!-- 03 商品名稱 -->
          <ElFormItem label="商品名稱" prop="name">
            <ElInput
              v-model="form.name"
              placeholder="例如：經典帆布側背包"
              :maxlength="100"
              show-word-limit
            />
          </ElFormItem>

          <!-- 04 商品描述 -->
          <ElFormItem label="商品描述" prop="description">
            <ElInput
              v-model="form.description"
              type="textarea"
              :rows="3"
              placeholder="介紹商品的特色、材質或用途"
              :maxlength="500"
              show-word-limit
            />
          </ElFormItem>
        </ElCard>

        <div class="form-side">
          <!-- a2 卡片 2 -->
          <ElCard shadow="never" class="form-card">
            <!-- 卡片標題 -->
            <div class="card-heading">
              <span class="card-number">02</span>
              <div>
                <h2>售價與庫存</h2>
                <p>設定這件商品的銷售資訊。</p>
              </div>
            </div>

            <!-- 05 商品價格 -->
            <ElFormItem label="售價（NT$）" prop="price">
              <ElInputNumber
                v-model="form.price"
                :min="0"
                :max="99999.99"
                :precision="1"
                :controls="false"
                style="width: 100%"
              />
            </ElFormItem>

            <!-- 06 商品庫存 -->
            <ElFormItem label="庫存數量" prop="stock">
              <ElInputNumber
                v-model="form.stock"
                :min="0"
                :precision="0"
                :controls="false"
                style="width: 100%"
              />
            </ElFormItem>
          </ElCard>

          <!-- a3 卡片 3 -->
          <ElCard shadow="never" class="form-card">
            <!-- 卡片標題 -->
            <div class="card-heading">
              <span class="card-number">03</span>
              <div>
                <h2>上傳圖片</h2>
                <p>設定商品圖片。</p>
              </div>
            </div>

            <!-- 07 商品圖片 -->
            <ElFormItem label="預覽圖片">
              <div class="image-field">
                <div v-if="previewImageUrls.length > 0" class="preview-grid">
                  <div v-for="imageUrl in previewImageUrls" :key="imageUrl" class="preview-frame">
                    <ElImage :src="imageUrl" fit="cover" class="product-preview" />
                  </div>
                </div>

                <span v-else class="preview-empty">尚未選擇圖片</span>

                <input
                  ref="uploadedImageFile"
                  type="file"
                  accept="image/jpeg,image/png,image/webp"
                  multiple
                  hidden
                  @change="onPreviewImageChange"
                />

                <ElButton
                  type="primary"
                  plain
                  native-type="button"
                  :disabled="isFormSubmitting"
                  @click="uploadedImageFile?.click()"
                >
                  請選擇商品圖片
                </ElButton>
              </div>
            </ElFormItem>
          </ElCard>
        </div>
      </div>

      <div class="form-actions">
        <RouterLink to="/productList" class="cancel-link"> 取消 </RouterLink>

        <ElButton type="primary" native-type="submit" :loading="isFormSubmitting">
          新增商品
        </ElButton>
      </div>
    </ElForm>
  </div>
</template>

<style scoped src="./CreateProduct.css"></style>
