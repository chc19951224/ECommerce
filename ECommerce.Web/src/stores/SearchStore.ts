import { defineStore } from 'pinia'
import { ProcessStatus } from '@/utils/ProcessStatus'

import type { ProductDto } from '@/types/ProductDto'

export const useSearchStore = defineStore('searchStore', {
  state: () => ({
    searchProduct: {} as ProductDto,
    searchStatus: ProcessStatus.AWAITING as string,
  }),

  actions: {
    /// 發送請求搜索單個商品
    async searchSingleProduct(keyword: string) {
      this.searchStatus = 'PROCESSING'
      try {
        const response = await fetch(`/api/products/${keyword}`)
        const data = await response.json()

        this.searchProduct = data
        this.searchStatus = 'SUCCEEDED'
      } catch (error) {
        console.log('搜索單個商品時，請求發送失敗：', error)
        this.searchStatus = 'FAILED'
      }
    },
  },
})
