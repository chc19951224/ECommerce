<script setup lang="ts">
import SiteMenubar from '@/components/Global/Menubar/SiteMenubar.vue'
</script>

<template>
  <header class="header text-white">
    <nav class="container">
      <div class="header-cnt">
        <section class="header-cnt-top fs-5 py-3 d-flex align-items-center justify-content-between">
          <aside class="header-cnt-top-l">
            <ul class="d-flex top-links align-items-center">
              <li>
                <router-link to="/"> 回到首頁 </router-link>
              </li>

              <li class="vert-line"></li>

              <li class="d-flex align-items-center">
                <span class="fs-5"> 關注我們 </span>

                <ul class="social-links d-flex align-items-center">
                  <li class="mx-2">
                    <a
                      aria-label="facebook"
                      href="www.facebook.com"
                      class="fs-5 p-2 d-inline-flex align-items-center justify-content-center"
                    >
                      <i class="bi bi-facebook"></i>
                    </a>
                  </li>

                  <li class="mx-2">
                    <a
                      aria-label="instagram"
                      href="www.instagram.com"
                      class="fs-5 p-2 d-inline-flex align-items-center justify-content-center"
                    >
                      <i class="bi bi-instagram"></i>
                    </a>
                  </li>
                </ul>
              </li>

              <li class="vert-line"></li>

              <li>
                <router-link to="/download"> Github </router-link>
              </li>
            </ul>
          </aside>

          <aside class="header-cnt-top-r">
            <ul class="top-links d-flex align-items-center">
              <li>
                <router-link to="/support" class="top-link-itm">
                  <span class="top-link-itm-ico mx-2">
                    <i class="bi bi-question-circle-fill"></i>
                  </span>

                  <span class="top-link-itm-txt"> 技術支援 </span>
                </router-link>
              </li>

              <li class="vert-line"></li>

              <li>
                <a href="http://localhost:3010/" class="admin-entry">
                  <span>管理後臺</span>
                  <i class="bi bi-arrow-up-right admin-entry-arrow" aria-hidden="true"></i>
                </a>
              </li>

              <template>
                <li>
                  <router-link to="/register">
                    <span class="top-link-itm-txt"> 註冊 </span>
                  </router-link>
                </li>

                <li class="vert-line"></li>

                <li>
                  <router-link to="/login">
                    <span class="top-link-itm-txt"> 登入 </span>
                  </router-link>
                </li>
              </template>
            </ul>
          </aside>
        </section>

        <!-- B. 主功能列表 -->
        <section class="header-cnt-bottom">
          <SiteMenubar />
        </section>
      </div>
    </nav>
  </header>
</template>

<style lang="scss" scoped>
@use './SiteHeader.scss';
</style>
