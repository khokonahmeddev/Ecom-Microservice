<script setup>
import { ref, onMounted } from 'vue'
import { apiClient } from '../api/client'

const customers = ref([])
const loading = ref(false)
const error = ref(null)

onMounted(async () => {
  loading.value = true
  error.value = null
  try {
    const data = await apiClient.get('/customers')
    customers.value = data.customers || data || []
  } catch (err) {
    error.value = 'Failed to load customers. Make sure the API gateway is running.'
    console.error(err)
  } finally {
    loading.value = false
  }
})
</script>

<template>
  <div class="customers-container">
    <h2>👥 Customers</h2>
    
    <div v-if="loading" class="loading">Loading customers...</div>
    
    <div v-else-if="error" class="error-message">
      <p>{{ error }}</p>
    </div>
    
    <div v-else-if="customers.length === 0" class="empty-state">
      <p>No customers found.</p>
      <small>Customers will appear here once they are registered.</small>
    </div>
    
    <div v-else class="customers-grid">
      <div v-for="customer in customers" :key="customer.id" class="customer-card">
        <div class="customer-avatar">{{ customer.name ? customer.name.charAt(0).toUpperCase() : 'C' }}</div>
        <div class="customer-info">
          <h3>{{ customer.name || 'Unknown Customer' }}</h3>
          <p v-if="customer.email" class="email">{{ customer.email }}</p>
          <p v-if="customer.phone" class="phone">📞 {{ customer.phone }}</p>
          <p v-if="customer.city && customer.country" class="location">
            📍 {{ customer.city }}, {{ customer.country }}
          </p>
        </div>
        <div class="customer-meta">
          <span v-if="customer.id" class="customer-id">#{{ customer.id }}</span>
        </div>
      </div>
    </div>
  </div>
</template>

<style scoped>
.customers-container {
  background: white;
  border-radius: 12px;
  padding: 30px;
  box-shadow: 0 8px 24px rgba(0, 0, 0, 0.1);
}

.customers-container h2 {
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

.customers-grid {
  display: grid;
  grid-template-columns: repeat(auto-fill, minmax(300px, 1fr));
  gap: 20px;
  margin-top: 20px;
}

.customer-card {
  background: linear-gradient(135deg, #f5f7fa 0%, #c3cfe2 100%);
  border: 2px solid #e0e0e0;
  border-radius: 10px;
  padding: 20px;
  display: flex;
  align-items: flex-start;
  gap: 15px;
  transition: all 0.3s ease;
  position: relative;
}

.customer-card:hover {
  transform: translateY(-3px);
  box-shadow: 0 12px 24px rgba(0, 0, 0, 0.15);
  border-color: #667eea;
}

.customer-avatar {
  width: 50px;
  height: 50px;
  background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
  color: white;
  border-radius: 50%;
  display: flex;
  align-items: center;
  justify-content: center;
  font-weight: 700;
  font-size: 20px;
  flex-shrink: 0;
}

.customer-info {
  flex: 1;
}

.customer-info h3 {
  margin: 0 0 8px 0;
  color: #333;
  font-size: 18px;
}

.email, .phone, .location {
  margin: 4px 0;
  color: #666;
  font-size: 13px;
}

.email {
  color: #667eea;
  font-weight: 500;
}

.customer-meta {
  position: absolute;
  top: 10px;
  right: 10px;
}

.customer-id {
  background: #667eea;
  color: white;
  padding: 4px 8px;
  border-radius: 4px;
  font-size: 11px;
  font-weight: 600;
}

small {
  color: #999;
  font-size: 12px;
}
</style>
