import { defineConfig } from 'vite'
import vue from '@vitejs/plugin-vue'

// https://vite.dev/config/
export default defineConfig({
  plugins: [vue()],
  server: {
    port: 5173,
    host: '0.0.0.0',
    proxy: {
      // When running inside Docker Compose, the gateway is reachable by the
      // service name `api-gateway` on the shared network. Use that host so the
      // dev server (running in the frontend container) can proxy API calls to
      // the gateway.
      '/api': {
        target: 'http://api-gateway:9000',
        changeOrigin: true,
        rewrite: (path) => path.replace(/^\/api/, '')
      }
    }
  }
})
