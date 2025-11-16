<script setup>
import { ref, onMounted } from 'vue'
import { apiClient } from '../api/client'

const orders = ref([])
const loading = ref(false)
const error = ref(null)
const newCustomerId = ref('')
const newProductId = ref('')
const newTotal = ref('')
const newInvoice = ref('')

onMounted(async () => {
  loading.value = true
  error.value = null
  try {
    const data = await apiClient.get('/orders')
    orders.value = data.orders || data || []
  } catch (err) {
    error.value = 'Failed to load orders. Make sure the API gateway is running.'
    console.error(err)
  } finally {
    loading.value = false
  }
})

const loadOrders = async () => {
  loading.value = true
  error.value = null
  try {
    const data = await apiClient.get('/orders')
    orders.value = data.orders || data || []
  } catch (err) {
    error.value = 'Failed to load orders.'
    console.error(err)
  } finally {
    loading.value = false
  }
}

const createOrder = async () => {
  try {
    const payload = {
      productId: Number(newProductId.value) || null,
      customerId: Number(newCustomerId.value) || null,
      grandTotal: Number(newTotal.value) || 0,
      invoiceNumber: newInvoice.value || undefined
    }
    await apiClient.post('/orders', payload)
    newProductId.value = ''
    newCustomerId.value = ''
    newTotal.value = ''
    newInvoice.value = ''
    await loadOrders()
  } catch (e) {
    console.error('Failed to create order', e)
    error.value = 'Failed to create order'
  }
}

const deleteOrder = async (id) => {
  if (!confirm('Delete this order?')) return
  try {
    await apiClient.delete(`/orders/${id}`)
    await loadOrders()
  } catch (e) {
    console.error('Failed to delete order', e)
    error.value = 'Failed to delete order'
  }
}

const getStatusBadgeClass = (status) => {
  const statusMap = {
    pending: 'badge-warning',
    processing: 'badge-info',
    completed: 'badge-success',
    cancelled: 'badge-danger'
  }
  return statusMap[String(status || '').toLowerCase()] || 'badge-default'
}

const formatCurrency = (value) => {
  if (value == null || isNaN(Number(value))) return '-'
  return Number(value).toLocaleString(undefined, { style: 'currency', currency: 'USD' })
}

const formatDate = (iso) => {
  if (!iso) return 'N/A'
  try {
    return new Date(iso).toLocaleString()
  } catch (e) {
    return iso
  }
}
</script>

<template>
  <div class="orders-container">
    <h2>🛒 Orders</h2>
    
    <div class="orders-actions">
      <div class="add-order-form">
        <input v-model="newProductId" placeholder="Product ID" type="number" min="1" />
        <input v-model="newCustomerId" placeholder="Customer ID (optional)" />
        <input v-model="newTotal" placeholder="Total (USD)" type="number" step="0.01" />
        <input v-model="newInvoice" placeholder="Invoice # (optional)" />
        <button class="btn btn-primary" @click="createOrder">Create Order</button>
      </div>
    </div>

    <div v-if="loading" class="loading">Loading orders...</div>
    
    <div v-else-if="error" class="error-message">
      <p>{{ error }}</p>
    </div>
    
    <div v-else-if="orders.length === 0" class="empty-state">
      <p>No orders found.</p>
      <small>Orders will appear here once they are created.</small>
    </div>
    
    <div v-else class="orders-list">
      <div v-for="order in orders" :key="order.id" class="order-card">
        <div class="order-header">
          <div>
            <h3>Order #{{ order.id }} <small class="invoice">{{ order.invoiceNumber ? `· ${order.invoiceNumber}` : '' }}</small></h3>
            <p v-if="order.customer_id" class="order-customer">Customer: {{ order.customer_id }}</p>
            <p v-else class="order-customer muted">Guest order</p>
          </div>
          <div class="order-meta">
            <span v-if="order.status" :class="['status-badge', getStatusBadgeClass(order.status)]">
              {{ (order.status || 'unknown').toString().replace(/^(.)/, s => s.toUpperCase()) }}
            </span>
            <div class="order-total">{{ formatCurrency(order.total ?? order.grandTotal ?? order.totalAmount) }}</div>
          </div>
        </div>

        <div class="order-details">
          <p class="created"><strong>Created:</strong> {{ formatDate(order.created_at || order.createdAt) }}</p>

          <div class="order-items" v-if="order.items && order.items.length">
            <strong>Items ({{ order.items.length }}):</strong>
            <ul class="items-list">
              <li v-for="(it, idx) in order.items" :key="idx" class="item-row">
                <span class="item-name">{{ it.name || it.title || `Product #${it.productId || it.product_id || it.id || idx + 1}` }}</span>
                <span class="item-qty">x{{ it.quantity ?? it.qty ?? 1 }}</span>
                <span class="item-price">{{ formatCurrency(it.price ?? it.unitPrice ?? it.amount) }}</span>
              </li>
            </ul>
          </div>

          <div v-else class="order-summary">
            <p v-if="order.productId" class="summary-item"><strong>Product ID:</strong> {{ order.productId }}</p>
            <p class="summary-item"><strong>Customer ID:</strong> {{ order.customerId || 'N/A' }}</p>
            <p class="summary-item"><strong>Status:</strong> {{ order.orderStatus ? 'Completed' : 'Pending' }}</p>
          </div>

          <div class="order-actions">
            <button class="btn btn-primary" aria-label="View order details">View details</button>
            <button class="btn" @click.prevent="deleteOrder(order.id)">Delete</button>
          </div>
        </div>
      </div>
    </div>
  </div>
</template>

<style scoped>
.orders-container {
  background: white;
  border-radius: 12px;
  padding: 30px;
  box-shadow: 0 8px 24px rgba(0, 0, 0, 0.1);
}

.orders-container h2 {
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

.orders-list {
  display: flex;
  flex-direction: column;
  gap: 20px;
}

.order-card {
  background: linear-gradient(135deg, #f5f7fa 0%, #c3cfe2 100%);
  border: 2px solid #e0e0e0;
  border-radius: 10px;
  padding: 20px;
  transition: all 0.3s ease;
}

.order-card:hover {
  box-shadow: 0 12px 24px rgba(0, 0, 0, 0.15);
  border-color: #667eea;
}

.order-header {
  display: flex;
  justify-content: space-between;
  align-items: flex-start;
  margin-bottom: 15px;
  padding-bottom: 15px;
  border-bottom: 1px solid rgba(0, 0, 0, 0.1);
}

.order-header h3 {
  margin: 0;
  color: #333;
  font-size: 20px;
}

.order-customer {
  margin: 5px 0 0 0;
  color: #666;
  font-size: 14px;
}

.status-badge {
  padding: 6px 12px;
  border-radius: 6px;
  font-size: 12px;
  font-weight: 600;
  text-transform: uppercase;
  letter-spacing: 0.5px;
}

.badge-warning {
  background: #fff3cd;
  color: #856404;
}

.badge-info {
  background: #d1ecf1;
  color: #0c5460;
}

.badge-success {
  background: #d4edda;
  color: #155724;
}

.badge-danger {
  background: #f8d7da;
  color: #721c24;
}

.badge-default {
  background: #e2e3e5;
  color: #383d41;
}

.order-details {
  display: grid;
  grid-template-columns: repeat(auto-fit, minmax(200px, 1fr));
  gap: 15px;
}

.order-details p {
  margin: 0;
  color: #666;
  font-size: 14px;
}

.order-items {
  grid-column: 1 / -1;
}

.order-meta {
  display: flex;
  align-items: center;
  gap: 12px;
}

.invoice {
  font-size: 12px;
  color: #888;
  margin-left: 8px;
}

.order-total {
  font-weight: 800;
  color: #222;
  font-size: 18px;
}

.items-list {
  list-style: none;
  margin: 8px 0 0 0;
  padding: 0;
}

.item-row {
  display: flex;
  justify-content: space-between;
  gap: 12px;
  padding: 8px 0;
  border-bottom: 1px dashed rgba(0,0,0,0.04);
}

.item-name {
  color: #333;
  font-weight: 600;
}

.item-qty, .item-price {
  color: #666;
  font-size: 13px;
}

.order-summary {
  grid-column: 1 / -1;
  padding: 12px;
  background: #f9f9f9;
  border-radius: 6px;
  border-left: 4px solid #667eea;
}

.summary-item {
  margin: 8px 0;
  color: #666;
  font-size: 14px;
}

.summary-item strong {
  color: #333;
  font-weight: 600;
}

.no-items {
  color: #999;
  font-style: italic;
  margin-top: 8px;
}

.order-actions {
  margin-top: 12px;
}

.btn {
  border: none;
  padding: 8px 12px;
  border-radius: 6px;
  cursor: pointer;
}

.btn-primary {
  background: #667eea;
  color: white;
}

small {
  color: #999;
  font-size: 12px;
}

.orders-actions .add-order-form {
  display: flex;
  gap: 8px;
  margin-bottom: 16px;
}

.orders-actions input[type="number"], .orders-actions input {
  padding: 8px;
  border-radius: 6px;
  border: 1px solid #ddd;
}

.order-actions .btn {
  margin-left: 8px;
}
</style>
