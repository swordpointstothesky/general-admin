import react from '@vitejs/plugin-react'
import { defineConfig } from 'vite'
import path from 'path'

// https://vite.dev/config/
export default defineConfig({
  plugins: [react()],
  resolve: {
    alias: {
      "@": path.resolve(__dirname, "./src"),
    },
  },
  server: {
    proxy: {
      '/api': {
        target: 'http://localhost:5161',
        changeOrigin: true,
        secure: false,
      },
      '/uploads': {
        target: 'http://localhost:5161',
        changeOrigin: true,
        secure: false,
      },
      '/hubs': {
            target: 'http://localhost:5161',
            changeOrigin: true,
            secure: false,
            ws: true,   // ✅ WebSocket 代理
        },
    }
  }
})
