import { defineStore } from 'pinia'
import { ElMessage } from 'element-plus'

import { RequestStatus } from '@/utils/RequestStatus'
import type { ProductDto, CreateProductRequest } from '@/types/product'

export const useProductStore = defineStore('productStore', {
  state: () => ({
    singleProduct: {} as ProductDto,
    listProduct: [] as ProductDto[],
    productStatus: RequestStatus.IDLE as string,
  }),

  getters: {},

  actions: {
    // 查詢全部商品
    async fetchAllProducts() {
      this.productStatus = 'LOADING'

      try {
        const response = await fetch('/api/product/all', {
          method: 'GET',
          headers: { 'Content-Type': 'application/json' },
        })

        // 檢查 1：回應
        if (!response.ok) {
          ElMessage('請求查詢商品失敗，API 未回應。')
          throw new Error(`查詢商品失敗，HTTP = ${response.status}`)
        }

        // 檢查 2：數據
        const data = await response.json()
        if (data == null) {
          ElMessage('請求查詢商品成功，但 API 回應空數據。')
          throw new Error(`請求查詢商品成功，但 API 回應空數據，DATA = ${data}`)
        }

        this.listProduct = data
        this.productStatus = 'SUCCEEDED'
      } catch (error) {
        this.productStatus = 'FAILED'

        throw error
      }
    },

    // 新增單個商品
    async createSingleProduct(request: CreateProductRequest) {
      this.productStatus = 'LOADING'

      const body = new FormData()
      body.append('categoryId', String(request.categoryId))
      body.append('brand', request.brand)
      body.append('name', request.name)
      body.append('description', request.description)
      body.append('price', String(request.price))
      body.append('stock', String(request.stock))

      for (const image of request.images) {
        body.append('images', image)
      }

      try {
        const response = await fetch('/api/product/create', {
          method: 'POST',
          body: body,
        })

        // 檢查 1：回應
        if (!response.ok) {
          ElMessage('請求新增商品失敗，API 未回應。')
          throw new Error(`請求新增商品失敗，API 未回應，HTTP = ${response.status}`)
        }

        const data = await response.json()
        // 檢查 2：數據
        if (data == null) {
          ElMessage('請求新增商品成功，但 API 回應空數據。')
          throw new Error(`請求新增商品成功，但 API 回應空數據，Data = ${data}`)
        }

        this.singleProduct = data
        this.productStatus = 'SUCCEEDED'
      } catch (error) {
        this.productStatus = 'FAILED'

        throw error
      }
    },
  },
})
