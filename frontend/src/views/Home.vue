<script setup>
</script>

<template>
  <div class="home-container">
    <div class="hero">
      <h1>Welcome to Ecom Microservices 🚀</h1>
      <p>A modern, scalable e-commerce platform built with microservices architecture</p>
    </div>

    <div class="stats-grid">
      <div class="stat-card">
        <div class="stat-icon">📦</div>
        <h3>Products</h3>
        <p>Browse and manage products from inventory service</p>
      </div>
      <div class="stat-card">
        <div class="stat-icon">🛒</div>
        <h3>Orders</h3>
        <p>Track and manage customer orders in real-time</p>
      </div>
      <div class="stat-card">
        <div class="stat-icon">📊</div>
        <h3>Inventory</h3>
        <p>Monitor stock levels and availability</p>
      </div>
      <div class="stat-card">
        <div class="stat-icon">👥</div>
        <h3>Customers</h3>
        <p>Manage customer information and profiles</p>
      </div>
    </div>

    <div class="tech-stack">
      <h2>Technology Stack</h2>
      <div class="tech-grid">
        <div class="tech-item">
          <h4>Frontend</h4>
          <ul>
            <li>Vue 3</li>
            <li>Vite</li>
            <li>Router</li>
          </ul>
        </div>
        <div class="tech-item">
          <h4>Gateway & Discovery</h4>
          <ul>
            <li>Spring Cloud Gateway</li>
            <li>Eureka Service Discovery</li>
            <li>LoadBalancer</li>
          </ul>
        </div>
        <div class="tech-item">
          <h4>Java/Spring Services</h4>
          <ul>
            <li>Spring Boot</li>
            <li>Spring Data JPA</li>
            <li>MySQL/MariaDB</li>
          </ul>
        </div>
        <div class="tech-item">
          <h4>PHP/Laravel Services</h4>
          <ul>
            <li>Laravel 12</li>
            <li>Nginx + PHP-FPM</li>
            <li>Composer</li>
          </ul>
        </div>
        <div class="tech-item">
          <h4>.NET Services</h4>
          <ul>
            <li>.NET 10</li>
            <li>Entity Framework Core</li>
            <li>Minimal APIs</li>
          </ul>
        </div>
        <div class="tech-item">
          <h4>Messaging & Data</h4>
          <ul>
            <li>RabbitMQ</li>
            <li>MariaDB</li>
            <li>Docker & Compose</li>
          </ul>
        </div>
      </div>
    </div>

    <div class="features">
      <h2>Key Features</h2>
      <ul class="features-list">
        <li>✨ <strong>Polyglot Architecture</strong> - Java, .NET, PHP services working in harmony</li>
        <li>🔍 <strong>Service Discovery</strong> - Automatic service registration and discovery with Eureka</li>
        <li>🌉 <strong>API Gateway</strong> - Centralized gateway routing with load balancing</li>
        <li>🔄 <strong>Async Messaging</strong> - RabbitMQ for inter-service communication</li>
        <li>🐳 <strong>Docker Containerization</strong> - Full Docker Compose orchestration</li>
        <li>📈 <strong>Scalable Design</strong> - Independent scaling of microservices</li>
        <li>🎨 <strong>Modern UI</strong> - Vue 3 with responsive design</li>
      </ul>
    </div>

    <div class="getting-started">
      <h2>Getting Started</h2>
      <ol class="steps">
        <li>Navigate to the <strong>Products</strong> page to view inventory items</li>
        <li>Check <strong>Orders</strong> to manage customer orders</li>
        <li>Monitor <strong>Inventory</strong> levels and stock status</li>
        <li>Manage <strong>Customers</strong> information and profiles</li>
      </ol>
    </div>
  </div>
</template>

<style scoped>
.home-container {
  color: #333;
}

.hero {
  background: white;
  border-radius: 12px;
  padding: 60px 30px;
  text-align: center;
  margin-bottom: 40px;
  box-shadow: 0 8px 24px rgba(0, 0, 0, 0.1);
}

.hero h1 {
  margin: 0 0 15px 0;
  font-size: 42px;
  color: #333;
  background: linear-gradient(90deg, #667eea 0%, #764ba2 100%);
  -webkit-background-clip: text;
  -webkit-text-fill-color: transparent;
  background-clip: text;
}

.hero p {
  margin: 0;
  font-size: 18px;
  color: #666;
}

.stats-grid {
  display: grid;
  grid-template-columns: repeat(auto-fit, minmax(250px, 1fr));
  gap: 20px;
  margin-bottom: 50px;
}

.stat-card {
  background: white;
  border-radius: 12px;
  padding: 25px;
  text-align: center;
  box-shadow: 0 8px 24px rgba(0, 0, 0, 0.1);
  transition: all 0.3s ease;
}

.stat-card:hover {
  transform: translateY(-5px);
  box-shadow: 0 12px 32px rgba(0, 0, 0, 0.15);
}

.stat-icon {
  font-size: 48px;
  margin-bottom: 10px;
}

.stat-card h3 {
  margin: 10px 0;
  color: #333;
  font-size: 20px;
}

.stat-card p {
  margin: 0;
  color: #666;
  font-size: 14px;
  line-height: 1.5;
}

.tech-stack {
  background: white;
  border-radius: 12px;
  padding: 40px 30px;
  margin-bottom: 40px;
  box-shadow: 0 8px 24px rgba(0, 0, 0, 0.1);
}

.tech-stack h2 {
  margin-top: 0;
  color: #333;
  font-size: 28px;
  margin-bottom: 30px;
  border-bottom: 3px solid #667eea;
  padding-bottom: 10px;
}

.tech-grid {
  display: grid;
  grid-template-columns: repeat(auto-fit, minmax(200px, 1fr));
  gap: 30px;
}

.tech-item h4 {
  margin: 0 0 15px 0;
  color: #667eea;
  font-size: 16px;
  font-weight: 600;
  text-transform: uppercase;
  letter-spacing: 1px;
}

.tech-item ul {
  list-style: none;
  margin: 0;
  padding: 0;
}

.tech-item li {
  margin: 8px 0;
  color: #666;
  padding-left: 20px;
  position: relative;
}

.tech-item li:before {
  content: '✓';
  position: absolute;
  left: 0;
  color: #667eea;
  font-weight: 700;
}

.features {
  background: white;
  border-radius: 12px;
  padding: 40px 30px;
  margin-bottom: 40px;
  box-shadow: 0 8px 24px rgba(0, 0, 0, 0.1);
}

.features h2 {
  margin-top: 0;
  color: #333;
  font-size: 28px;
  margin-bottom: 30px;
  border-bottom: 3px solid #667eea;
  padding-bottom: 10px;
}

.features-list {
  list-style: none;
  margin: 0;
  padding: 0;
}

.features-list li {
  margin: 15px 0;
  padding: 12px;
  background: linear-gradient(90deg, rgba(102, 126, 234, 0.1) 0%, rgba(118, 75, 162, 0.1) 100%);
  border-left: 4px solid #667eea;
  border-radius: 4px;
  color: #333;
  font-size: 15px;
  line-height: 1.6;
}

.getting-started {
  background: white;
  border-radius: 12px;
  padding: 40px 30px;
  box-shadow: 0 8px 24px rgba(0, 0, 0, 0.1);
}

.getting-started h2 {
  margin-top: 0;
  color: #333;
  font-size: 28px;
  margin-bottom: 30px;
  border-bottom: 3px solid #667eea;
  padding-bottom: 10px;
}

.steps {
  margin: 0;
  padding-left: 20px;
  color: #333;
}

.steps li {
  margin: 15px 0;
  font-size: 16px;
  line-height: 1.6;
}

.steps strong {
  color: #667eea;
  font-weight: 600;
}
</style>
