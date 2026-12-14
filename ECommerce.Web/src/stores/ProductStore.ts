// ============================== 匯入 ==============================

// A. 套件
import { defineStore } from 'pinia'

// 工具類
import { RequestStatus } from '@/utils/RequestStatus'

// 資料結構
import type { ProductDto } from '@/types/ProductDto'

// ============================== 核心 ==============================

export const useProductStore = defineStore('productStore', {
  state: () => ({
    singleProduct: null as ProductDto | null,
    listProducts: [] as ProductDto[],
    productStoreStatus: RequestStatus.IDLE as string,
  }),

  getters: {},

  actions: {
    // A. 請求查詢全部商品
    async fetchAllProducts() {
      this.productStoreStatus = RequestStatus.LOADING

      try {
        const response = await fetch('/api/product/all')
        if (!response.ok) {
          throw new Error(`查詢全部商品，伺服器未回應，HTTP = ${response.status}`)
        }

        const products = await response.json()
        if (products == null) {
          throw new Error(`查詢全部商品，伺服器未回應，HTTP = ${response.status}`)
        }

        this.listProducts = products
        this.productStoreStatus = RequestStatus.SUCCEEDED
      } catch (error) {
        this.productStoreStatus = RequestStatus.FAILED
        throw `請求失敗${error}`
      }
    },

    // B. 請求查詢單件商品
    async fetchSingleProduct(productId: string) {
      this.productStoreStatus = RequestStatus.LOADING

      try {
        const response = await fetch(`/api/product/${productId}`, {
          method: 'GET',
          headers: { 'Content-Type': 'application/json' },
        })
        if (!response.ok) {
          throw new Error(`查詢單件商品，伺服器未回應，HTTP = ${response.status}`)
        }

        const product = await response.json()
        if (product == null) {
          throw new Error(`查詢全部商品，伺服器未回應，HTTP = ${response.status}`)
        }

        this.singleProduct = product
        this.productStoreStatus = RequestStatus.SUCCEEDED
      } catch (error) {
        this.productStoreStatus = RequestStatus.FAILED
        throw `請求失敗${error}`
      }
    },
  },
})
