<script setup>
import { ref, onMounted } from 'vue'
import { apiClient } from '../api/client'

const inventory = ref([])
const loading = ref(false)
const error = ref(null)

const newProductId = ref('')
const newQuantity = ref(1)

const loadInventory = async () => {
  loading.value = true
  error.value = null
  try {
    const data = await apiClient.get('/inventory/items')
    inventory.value = data.inventory || data || []
  } catch (err) {
    error.value = 'Failed to load inventory. Make sure the API gateway is running.'
    console.error(err)
  } finally {
    loading.value = false
  }
}

onMounted(loadInventory)

const getStockColor = (quantity) => {
  if (quantity > 50) return '#27ae60' // green
  if (quantity > 20) return '#f39c12' // orange
  return '#e74c3c' // red
}

const createItem = async () => {
  try {
    const payload = { productId: Number(newProductId.value), quantity: Number(newQuantity.value) }
    await apiClient.post('/inventory/items', payload)
    newProductId.value = ''
    newQuantity.value = 1
    await loadInventory()
  } catch (e) {
    console.error('Failed to create inventory item', e)
    error.value = 'Failed to create item'
  }
}

const deleteItem = async (id) => {
  if (!confirm('Delete this inventory item?')) return
  try {
    await apiClient.delete(`/inventory/items/${id}`)
    await loadInventory()
  } catch (e) {
    console.error('Failed to delete item', e)
    error.value = 'Failed to delete item'
  }
}

const changeQuantity = async (item, delta) => {
  try {
    const updated = { ...item, quantity: Number(item.quantity) + delta }
    await apiClient.put(`/inventory/items/${item.id}`, updated)
    await loadInventory()
  } catch (e) {
    console.error('Failed to update item', e)
    error.value = 'Failed to update item'
  }
}
</script>

<template>
  <div class="inventory-container">
    <h2>📊 Inventory</h2>
    
    <div class="inventory-actions">
      <div class="add-form">
        <input v-model="newProductId" placeholder="Product ID" type="number" min="1" />
        <input v-model.number="newQuantity" placeholder="Quantity" type="number" min="1" />
        <button class="btn btn-primary" @click="createItem">Add Item</button>
      </div>
    </div>

    <div v-if="loading" class="loading">Loading inventory...</div>
    
    <div v-else-if="error" class="error-message">
      <p>{{ error }}</p>
    </div>
    
    <div v-else-if="inventory.length === 0" class="empty-state">
      <p>No inventory items found.</p>
      <small>Inventory items will appear here once they are added.</small>
    </div>
    
    <div v-else class="inventory-table-wrapper">
      <table class="inventory-table">
        <thead>
          <tr>
            <th>Item ID</th>
            <th>Product ID</th>
            <th>Quantity</th>
            <th>Status</th>
            <th>Last Updated</th>
          </tr>
        </thead>
        <tbody>
          <tr v-for="item in inventory" :key="item.id" class="inventory-row">
            <td class="item-id">#{{ item.id }}</td>
            <td class="product-id">{{ item.productId || item.product_id || 'N/A' }}</td>
            <td>
              <div class="quantity-cell">
                <span class="quantity" :style="{ color: getStockColor(item.quantity) }">
                  {{ item.quantity }}
                </span>
              </div>
            </td>
            <td>
              <span 
                :class="[
                  'status-indicator',
                  item.quantity > 50 ? 'status-high' : item.quantity > 20 ? 'status-medium' : 'status-low'
                ]"
              >
                {{ item.quantity > 50 ? 'High' : item.quantity > 20 ? 'Medium' : 'Low' }}
              </span>
            </td>
            <td class="last-updated">
              {{ item.updated_at ? new Date(item.updated_at).toLocaleDateString() : 'N/A' }}
            </td>
            <td class="row-actions">
              <button class="btn" @click.prevent="changeQuantity(item, -1)">−</button>
              <button class="btn" @click.prevent="changeQuantity(item, 1)">+</button>
              <button class="btn" @click.prevent="deleteItem(item.id)">Delete</button>
            </td>
          </tr>
        </tbody>
      </table>
    </div>
  </div>
</template>

<style scoped>
.inventory-container {
  background: white;
  border-radius: 12px;
  padding: 30px;
  box-shadow: 0 8px 24px rgba(0, 0, 0, 0.1);
}

.inventory-container h2 {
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

.inventory-table-wrapper {
  overflow-x: auto;
  border-radius: 8px;
  border: 1px solid #e0e0e0;
}

.inventory-table {
  width: 100%;
  border-collapse: collapse;
  font-size: 14px;
}

.inventory-table thead {
  background: linear-gradient(90deg, #667eea 0%, #764ba2 100%);
  color: white;
  font-weight: 600;
}

.inventory-table th {
  padding: 15px;
  text-align: left;
  font-size: 13px;
  text-transform: uppercase;
  letter-spacing: 0.5px;
}

.inventory-table td {
  padding: 12px 15px;
  border-bottom: 1px solid #f0f0f0;
}

.inventory-actions .add-form {
  display: flex;
  gap: 8px;
  margin-bottom: 16px;
}

.inventory-actions input[type="number"] {
  width: 140px;
  padding: 8px;
  border-radius: 6px;
  border: 1px solid #ddd;
}

.row-actions {
  display: flex;
  gap: 8px;
  align-items: center;
}

.btn {
  border: none;
  padding: 6px 10px;
  border-radius: 6px;
  cursor: pointer;
}

.btn-primary {
  background: #667eea;
  color: white;
}

.inventory-row:hover {
  background-color: #f9f9f9;
}

.item-id {
  font-weight: 600;
  color: #667eea;
}

.product-id {
  color: #666;
}

.quantity-cell {
  display: flex;
  align-items: center;
}

.quantity {
  font-weight: 700;
  font-size: 16px;
}

.status-indicator {
  display: inline-block;
  padding: 4px 12px;
  border-radius: 20px;
  font-size: 12px;
  font-weight: 600;
  text-transform: uppercase;
}

.status-high {
  background: #d4edda;
  color: #155724;
}

.status-medium {
  background: #fff3cd;
  color: #856404;
}

.status-low {
  background: #f8d7da;
  color: #721c24;
}

.last-updated {
  color: #999;
  font-size: 13px;
}

small {
  color: #999;
  font-size: 12px;
}
</style>
