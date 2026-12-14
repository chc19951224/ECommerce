import { defineStore } from 'pinia'
import { ElMessage } from 'element-plus'

import { RequestStatus } from '@/utils/RequestStatus'

import type { CreateCategoryRequest, CategoryDto } from '@/types/category'

export const useCategoryStore = defineStore('categoryStore', {
  state: () => ({
    singleCategory: {} as CategoryDto,
    listCategory: [] as CategoryDto[],
    categoryStatus: RequestStatus.IDLE as string,
  }),

  getters: {},

  actions: {
    // 查詢全部分類
    async fetchAllCategories() {
      this.categoryStatus = 'LOADING'

      try {
        const response = await fetch('/api/category/all', {
          method: 'GET',
          headers: { 'Content-Type': 'application/json' },
        })

        // 檢查 1：回應
        if (!response.ok) {
          ElMessage('請求查詢全部商品失敗，API 未回應。')
          throw new Error(`請求查詢全部商品失敗，API 未回應，HTTP Code = ${response.status}`)
        }

        const data = await response.json()
        console.log('Data = ', data)
        // 檢查 2：數據
        if (data == null) {
          ElMessage('請求查詢全部商品成功，但 API 回應空數據。')
          throw new Error(`請求查詢全部商品成功，但 API 回應空數據，Data = ${data}`)
        }

        this.listCategory = data
        this.categoryStatus = 'SUCCEEDED'
      } catch (error) {
        this.categoryStatus = 'FAILED'

        throw error
      }
    },

    // 新增分類
    async createSingleCategory(request: CreateCategoryRequest) {
      this.categoryStatus = RequestStatus.LOADING

      const body = new FormData()
      body.append('name', request.name)
      body.append('description', request.description)
      body.append('image', request.image)

      try {
        const response = await fetch('/api/category/create', {
          method: 'POST',
          body: body,
        })

        // 檢查 1：回應
        if (!response.ok) {
          ElMessage('請求新增分類失敗，API 未回應。')
          throw new Error(`請求新增分類失敗，API 未回應，HTTP = ${response.status}`)
        }

        const data = await response.json()
        // 檢查 2：數據
        if (data == null) {
          ElMessage('請求新增分類成功，但 API 回應空數據。')
          throw new Error(`請求新增分類成功，但 API 回應空數據，Data = ${data}`)
        }

        this.singleCategory = data
        this.categoryStatus = RequestStatus.SUCCEEDED
      } catch (error) {
        this.categoryStatus = RequestStatus.FAILED

        throw error
      }
    },
  },
})
