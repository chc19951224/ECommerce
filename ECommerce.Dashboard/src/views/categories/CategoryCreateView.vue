<script setup lang="ts">
// ============================== 匯入 ==============================
// A. 套件
import { ElMessage, type FormInstance, type FormRules } from 'element-plus'
import { onUnmounted, reactive, ref } from 'vue'

// B. 存儲庫
import { useCategoryStore } from '@/stores/categoryStore'

// C. 資料結構
import type { CategoryFormState, CreateCategoryRequest } from '@/types/category'

// ============================== 核心 ==============================

// #region -------------------- A. 讀存儲庫 --------------------
const categoryStore = useCategoryStore()
// #endregion

// #region -------------------- B. 檔案上傳 --------------------
const uploadedImageFile = ref<HTMLInputElement | null>(null)
const previewImageUrl = ref('')

// 清空已加載的預覽圖片
function clearPreviewImage() {
  if (previewImageUrl.value) {
    URL.revokeObjectURL(previewImageUrl.value)
    previewImageUrl.value = ''
  }
}

// 上傳圖片與預覽圖片加載事件
function onPreviewImageChange() {
  clearPreviewImage()

  const image = uploadedImageFile.value?.files?.[0]
  if (image) {
    previewImageUrl.value = URL.createObjectURL(image)
  }
}
// #endregion

// #region -------------------- C. 表單提交 --------------------

// 表單提交信號
const isFormSubmitting = ref(false)

// 表單默認值
const form = reactive<CategoryFormState>({
  name: '',
  description: '',
})

// 表單檢驗
const formRef = ref<FormInstance>()

// 表單規則
const rules: FormRules = {
  name: [
    {
      required: true,
      whitespace: true,
      message: '請輸入分類名稱',
      trigger: 'blur',
    },
    {
      max: 50,
      message: '分類名稱最多 50 字',
      trigger: 'blur',
    },
  ],

  description: [
    {
      max: 100,
      message: '分類描述內容最多 100 字',
      trigger: 'blur',
    },
  ],

  image: [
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

  // 檢查 2：表單內容
  const valid = await formRef.value.validate().catch(() => false)
  if (!valid) {
    return
  }

  // 檢查 3：上傳圖片
  const imageFile = uploadedImageFile.value?.files?.[0]
  if (!imageFile) {
    ElMessage.warning('未選擇任何分類圖片')
    return
  }

  const requestBody: CreateCategoryRequest = {
    name: form.name.trim(),
    description: form.description.trim(),
    image: imageFile,
  }

  isFormSubmitting.value = true

  try {
    await categoryStore.createSingleCategory(requestBody)
    ElMessage.success('分類添加成功')

    // 清空表單
    formRef.value.resetFields()
    clearUploadedFile()
  } catch (error) {
    ElMessage.error('分類添加失敗，請查看控制臺與網絡')
    console.error('分類新增失敗：', error)
  } finally {
    isFormSubmitting.value = false
  }
}

// 清除選擇的檔案
function clearUploadedFile() {
  if (uploadedImageFile.value) {
    uploadedImageFile.value.value = ''
  }

  clearPreviewImage()
}
// #endregion

// ============================== 挂載 ==============================

onUnmounted(clearPreviewImage)
</script>

<template>
  <div class="create-page">
    <!-- A1 頁面標題 -->
    <header class="page-header">
      <div>
        <p class="eyebrow">CATEGORY MANAGEMENT / CREATE</p>
        <h1>添加分類</h1>
        <p class="page-description">建立分類，方便之後整理商品。</p>
      </div>
    </header>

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
              <p>設定分類名稱與描述。</p>
            </div>
          </div>

          <!-- 01 分類名稱 -->
          <ElFormItem label="分類名稱" prop="name">
            <ElInput v-model="form.name" placeholder="例如：包款" :maxlength="50" show-word-limit />
          </ElFormItem>

          <!-- 02 分類描述 -->
          <ElFormItem label="分類描述" prop="description">
            <ElInput
              v-model="form.description"
              placeholder="例如：女士專用的手提包"
              :maxlength="100"
              show-word-limit
            />
          </ElFormItem>
        </ElCard>

        <!-- a2 卡片 2 -->
        <ElCard shadow="never" class="form-card">
          <!-- 卡片標題 -->
          <div class="card-heading">
            <span class="card-number">02</span>

            <div>
              <h2>上傳圖片</h2>
              <p>設定分類圖片。</p>
            </div>
          </div>

          <!-- 03 分類圖片 -->
          <ElFormItem label="預覽圖片">
            <div class="image-field">
              <!-- 預覽圖 -->
              <div class="preview-frame">
                <ElImage
                  v-if="previewImageUrl"
                  :src="previewImageUrl"
                  fit="cover"
                  class="category-preview"
                />

                <span v-else class="preview-empty">尚未選擇圖片</span>
              </div>

              <!-- 接收檔案 -->
              <input
                ref="uploadedImageFile"
                type="file"
                accept="image/jpeg, image/png, image/webp"
                hidden
                @change="onPreviewImageChange"
              />

              <!-- 選擇檔案 -->
              <ElButton
                type="primary"
                plain
                native-type="button"
                :disabled="isFormSubmitting"
                @click="uploadedImageFile?.click()"
              >
                請選擇分類圖片
              </ElButton>
            </div>
          </ElFormItem>
        </ElCard>
      </div>

      <div class="form-actions">
        <RouterLink to="/categoryList" class="cancel-link"> 取消 </RouterLink>

        <ElButton type="primary" native-type="submit" :loading="isFormSubmitting">
          新增分類
        </ElButton>
      </div>
    </ElForm>
  </div>
</template>

<style scoped src="./CreateCategory.css"></style>
