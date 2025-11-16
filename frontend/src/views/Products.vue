<script setup>
import { ref, onMounted } from 'vue'
import { apiClient } from '../api/client'

const products = ref([])
const loading = ref(false)
const error = ref(null)

onMounted(async () => {
  loading.value = true
  error.value = null
  try {
    const data = await apiClient.get('/products')
    products.value = data.products || data || []
  } catch (err) {
    error.value = 'Failed to load products. Make sure the API gateway is running.'
    console.error(err)
  } finally {
    loading.value = false
  }
})
</script>

<template>
  <div class="products-container">
    <h2>📦 Products</h2>
    
    <div v-if="loading" class="loading">Loading products...</div>
    
    <div v-else-if="error" class="error-message">
      <p>{{ error }}</p>
    </div>
    
    <div v-else-if="products.length === 0" class="empty-state">
      <p>No products available at the moment.</p>
      <small>Try creating products through the API.</small>
    </div>
    
    <div v-else class="products-grid">
      <div v-for="product in products" :key="product.id" class="product-card">
        <div class="product-header">
          <h3>{{ product.name || product.title || 'Product' }}</h3>
          <span class="product-id">#{{ product.id }}</span>
        </div>
        <p v-if="product.description" class="product-description">
          {{ product.description }}
        </p>
        <div class="product-footer">
          <span v-if="product.price" class="product-price">${{ product.price }}</span>
          <span v-if="product.stock" class="product-stock">Stock: {{ product.stock }}</span>
        </div>
      </div>
    </div>
  </div>
</template>

<style scoped>
.products-container {
  background: white;
  border-radius: 12px;
  padding: 30px;
  box-shadow: 0 8px 24px rgba(0, 0, 0, 0.1);
}

.products-container h2 {
  margin-top: 0;
  color: #333;
  font-size: 28px;
  margin-bottom: 30px;
  border-bottom: 3px solid #667eea;
  padding-bottom: 10px;
  display: inline-block;
}

.loading, .empty-state {
  text-align: center;
  padding: 40px;
  color: #666;
  font-size: 16px;
}

.error-message {
  background: #fee;
  border: 1px solid #fcc;
  color: #c33;
  padding: 15px;
  border-radius: 8px;
  margin: 20px 0;
}

.products-grid {
  display: grid;
  grid-template-columns: repeat(auto-fill, minmax(280px, 1fr));
  gap: 20px;
  margin-top: 20px;
}

.product-card {
  background: linear-gradient(135deg, #f5f7fa 0%, #c3cfe2 100%);
  border: 2px solid #e0e0e0;
  border-radius: 10px;
  padding: 20px;
  transition: all 0.3s ease;
  cursor: pointer;
}

.product-card:hover {
  transform: translateY(-5px);
  box-shadow: 0 12px 24px rgba(0, 0, 0, 0.15);
  border-color: #667eea;
}

.product-header {
  display: flex;
  justify-content: space-between;
  align-items: flex-start;
  margin-bottom: 10px;
}

.product-header h3 {
  margin: 0;
  color: #333;
  font-size: 18px;
}

.product-id {
  background: #667eea;
  color: white;
  padding: 4px 8px;
  border-radius: 4px;
  font-size: 12px;
  font-weight: 600;
}

.product-description {
  color: #666;
  font-size: 14px;
  margin: 10px 0;
  line-height: 1.4;
}

.product-footer {
  display: flex;
  justify-content: space-between;
  align-items: center;
  margin-top: 15px;
  padding-top: 10px;
  border-top: 1px solid rgba(0, 0, 0, 0.1);
}

.product-price {
  font-size: 20px;
  font-weight: 700;
  color: #667eea;
}

.product-stock {
  font-size: 12px;
  color: #999;
  background: rgba(0, 0, 0, 0.05);
  padding: 4px 8px;
  border-radius: 4px;
}

small {
  color: #999;
  font-size: 12px;
}
</style>
