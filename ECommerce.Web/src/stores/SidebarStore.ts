import { defineStore } from 'pinia'

export const useSidebarStore = defineStore('sidebar', {
  state: () => ({
    IsSidebarOn: false,
  }),

  actions: {
    // 打開側邊欄
    setSidebarOn() {
      this.IsSidebarOn = true
    },

    // 關閉側邊欄
    setSidebarOff() {
      this.IsSidebarOn = false
    },
  },
})
