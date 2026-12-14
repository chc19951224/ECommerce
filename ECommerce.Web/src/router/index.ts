import { createRouter, createWebHistory } from 'vue-router'

const router = createRouter({
  history: createWebHistory(import.meta.env.BASE_URL),
  routes: [
    // 首頁頁面路徑
    {
      path: '/',
      component: () => import('@/views/Home/HomeView.vue'),
    },

    // 注冊頁面路徑
    // {
    //   path:'/register',
    //   component:()=>import()
    // },

    // 搜索頁面路徑
    {
      path: '/search/product/:id',
      component: () => import('@/views/Home/SearchView.vue'),
    },

    // 商品頁面路徑
    {
      path: '/product/:id',
      component: () => import('@/views/Product/ProductView.vue'),
    },
  ],
})

export default router
