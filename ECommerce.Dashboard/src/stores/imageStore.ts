import { defineStore } from 'pinia'

import { RequestStatus } from '@/utils/RequestStatus'
import type { ProductImageDto } from '@/types/ImageDto'

export const useIamgeStore = defineStore('imageStore', {
  state: () => ({
    imageStatus: RequestStatus.IDLE as string,
    images: [] as ProductImageDto[],
  }),

  actions: {
    // 查詢所有商品圖片
    async fetchAllProductImages() {
      this.imageStatus = 'LOADING'

      try {
        const response = await fetch('/api/products/images')
        if (!response.ok) {
          throw new Error(`請求查詢所有商品圖片失敗，HTTP狀態碼：, ${response.status}`)
        }

        const data = await response.json()
        console.log('數據：', data)
        this.images = data
        this.imageStatus = 'SUCCEEDED'
      } catch {
        this.imageStatus = 'FAILED'
        console.log('請求查詢所有商品圖片時，發生錯誤')
      }
    },
  },
})
