import { defineStore } from 'pinia'
import { RequestStatus } from '@/utils/RequestStatus'

type CategoryDto = {
  id: number
  name: string
  description: string
  image: string
}

export const useCategoryStore = defineStore('categoryStore', {
  state: () => ({
    SingleCategory: {} as CategoryDto,
    listCategories: [] as CategoryDto[],
    categoryStoreStatus: RequestStatus.IDLE as string,
  }),

  getters: {},

  actions: {
    // 請求查詢全部分類
    async fetchAllCategories() {
      this.categoryStoreStatus = RequestStatus.LOADING

      try {
        const response = await fetch('/api/category/all')
        if (!response.ok) {
          throw new Error(`查詢全部分類，伺服器未回應，HTTP = ${response.status}`)
        }

        const categories = await response.json()
        if (categories == null) {
          throw new Error(`查詢全部分類，伺服器未回應，HTTP = ${response.status}`)
        }

        this.listCategories = categories
        this.categoryStoreStatus = RequestStatus.SUCCEEDED
      } catch (error) {
        this.categoryStoreStatus = RequestStatus.FAILED
        throw `請求失敗${error}`
      }
    },
  },
})
