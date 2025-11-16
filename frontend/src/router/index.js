import { createRouter, createWebHistory } from 'vue-router'
import Home from '../views/Home.vue'
import Products from '../views/Products.vue'
import Orders from '../views/Orders.vue'
import Inventory from '../views/Inventory.vue'
import Customers from '../views/Customers.vue'

const routes = [
  {
    path: '/',
    name: 'Home',
    component: Home
  },
  {
    path: '/products',
    name: 'Products',
    component: Products
  },
  {
    path: '/orders',
    name: 'Orders',
    component: Orders
  },
  {
    path: '/inventory',
    name: 'Inventory',
    component: Inventory
  },
  {
    path: '/customers',
    name: 'Customers',
    component: Customers
  }
]

const router = createRouter({
  history: createWebHistory(),
  routes
})

export default router
