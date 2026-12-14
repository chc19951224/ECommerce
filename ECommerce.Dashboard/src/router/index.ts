import { createRouter, createWebHistory } from 'vue-router'

import IndexView from '@/views/index/IndexView.vue'
import CategoryListView from '@/views/categories/CategoryListView.vue'
import CategoryCreateView from '@/views/categories/CategoryCreateView.vue'
import ProductListView from '@/views/products/ProductListView.vue'
import ProductCreateView from '@/views/products/ProductCreateView.vue'

import DashboardView from '@/views/dashboard/DashboardView.vue'

const router = createRouter({
  history: createWebHistory(import.meta.env.BASE_URL),

  routes: [
    {
      path: '/',
      component: IndexView,

      children: [
        {
          path: '',
          component: DashboardView,
        },

        {
          path: 'categoryList',
          component: CategoryListView,
        },
        {
          path: 'categoryCreate',
          component: CategoryCreateView,
        },

        {
          path: 'productList',
          component: ProductListView,
        },
        {
          path: 'productCreate',
          component: ProductCreateView,
        },
      ],
    },
  ],
})

export default router
