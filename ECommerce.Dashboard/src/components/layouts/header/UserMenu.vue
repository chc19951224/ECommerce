<script setup lang="ts">
import avatar from '@/assets/images/user/avatar.webp'

const previewUser = {
  userName: '示範使用者',
  email: 'preview@example.com',
}
</script>

<template>
  <ElPopover
    placement="bottom-end"
    :width="240"
    :offset="10"
    trigger="hover"
    :show-arrow="false"
    popper-class="user-menu-popover"
    popper-style="padding: 5px 16px;"
  >
    <template #reference>
      <img
        :src="avatar"
        alt="使用者選單"
        class="h-9 w-9 cursor-pointer rounded-full object-cover"
      />
    </template>

    <div class="flex items-center gap-3 py-3">
      <img :src="avatar" alt="" class="h-10 w-10 rounded-full object-cover" />

      <div class="min-w-0">
        <!-- 使用者名稱 -->
        <span class="block truncate text-sm font-medium text-g-800">
          {{ previewUser.userName }}
        </span>

        <!-- 使用者電子郵件 -->
        <span class="block truncate text-xs text-g-500">
          {{ previewUser.email }}
        </span>
      </div>
    </div>
  </ElPopover>
</template>
