// Use a relative API base by default so the Vite dev server proxy ("/api")
// can forward requests to the API Gateway during development. In production
// consumers can set VITE_API_BASE_URL to the full gateway URL if needed.
const API_BASE_URL = import.meta.env.VITE_API_BASE_URL || '/api'

export const apiClient = {
  async get(endpoint) {
    try {
  // Ensure we don't accidentally produce double slashes when joining
  const url = `${API_BASE_URL.replace(/\/$/, '')}/${endpoint.replace(/^\//, '')}`
  const response = await fetch(url)
      if (!response.ok) {
        throw new Error(`HTTP error! status: ${response.status}`)
      }
      return await response.json()
    } catch (error) {
      console.error(`API Error (${endpoint}):`, error)
      throw error
    }
  },

  async post(endpoint, data) {
    try {
  const url = `${API_BASE_URL.replace(/\/$/, '')}/${endpoint.replace(/^\//, '')}`
  const response = await fetch(url, {
        method: 'POST',
        headers: {
          'Content-Type': 'application/json'
        },
        body: JSON.stringify(data)
      })
      if (!response.ok) {
        throw new Error(`HTTP error! status: ${response.status}`)
      }
      return await response.json()
    } catch (error) {
      console.error(`API Error (${endpoint}):`, error)
      throw error
    }
  },

  async put(endpoint, data) {
    try {
      const url = `${API_BASE_URL.replace(/\/$/, '')}/${endpoint.replace(/^\//, '')}`
      const response = await fetch(url, {
        method: 'PUT',
        headers: {
          'Content-Type': 'application/json'
        },
        body: JSON.stringify(data)
      })
      if (!response.ok) {
        throw new Error(`HTTP error! status: ${response.status}`)
      }
      return await response.json()
    } catch (error) {
      console.error(`API Error (PUT ${endpoint}):`, error)
      throw error
    }
  },

  async delete(endpoint) {
    try {
      const url = `${API_BASE_URL.replace(/\/$/, '')}/${endpoint.replace(/^\//, '')}`
      const response = await fetch(url, { method: 'DELETE' })
      if (!response.ok) {
        throw new Error(`HTTP error! status: ${response.status}`)
      }
      if (response.status === 204) return null
      return await response.json()
    } catch (error) {
      console.error(`API Error (DELETE ${endpoint}):`, error)
      throw error
    }
  }
}
