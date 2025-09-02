// src/services/apiService.js
const API_BASE_URL = 'http://localhost:5000/api'

export const apiService = {
  // Get all subscriptions
  async getSubscriptions() {
    try {
      const response = await fetch(`${API_BASE_URL}/subscriptions`)
      if (!response.ok) {
        throw new Error(`HTTP error! status: ${response.status}`)
      }
      return await response.json()
    } catch (error) {
      console.error('Error fetching subscriptions:', error)
      throw error
    }
  },

  // Get subscription by ID
  async getSubscription(id) {
    try {
      const response = await fetch(`${API_BASE_URL}/subscriptions/${id}`)
      if (!response.ok) {
        if (response.status === 404) {
          return null
        }
        throw new Error(`HTTP error! status: ${response.status}`)
      }
      return await response.json()
    } catch (error) {
      console.error(`Error fetching subscription ${id}:`, error)
      throw error
    }
  },

  // Create new subscription
  async createSubscription(subscription) {
    try {
      const response = await fetch(`${API_BASE_URL}/subscriptions`, {
        method: 'POST',
        headers: {
          'Content-Type': 'application/json'
        },
        body: JSON.stringify(subscription)
      })
      
      if (!response.ok) {
        throw new Error(`HTTP error! status: ${response.status}`)
      }
      
      return await response.json()
    } catch (error) {
      console.error('Error creating subscription:', error)
      throw error
    }
  },

  // Update subscription
  async updateSubscription(id, subscription) {
    try {
      const response = await fetch(`${API_BASE_URL}/subscriptions/${id}`, {
        method: 'PUT',
        headers: {
          'Content-Type': 'application/json'
        },
        body: JSON.stringify(subscription)
      })
      
      if (!response.ok) {
        throw new Error(`HTTP error! status: ${response.status}`)
      }
      
      return await response.json()
    } catch (error) {
      console.error(`Error updating subscription ${id}:`, error)
      throw error
    }
  },

  // Delete subscription
  async deleteSubscription(id) {
    try {
      const response = await fetch(`${API_BASE_URL}/subscriptions/${id}`, {
        method: 'DELETE'
      })
      
      if (!response.ok) {
        throw new Error(`HTTP error! status: ${response.status}`)
      }
      
      return true
    } catch (error) {
      console.error(`Error deleting subscription ${id}:`, error)
      throw error
    }
  },

  // Check expiring subscriptions
  async checkExpiringSubscriptions(daysWarning = 30) {
    try {
      const response = await fetch(`${API_BASE_URL}/notifications/check-expiring`, {
        method: 'POST',
        headers: {
          'Content-Type': 'application/json'
        },
        body: JSON.stringify({ daysWarning })
      })
      
      if (!response.ok) {
        throw new Error(`HTTP error! status: ${response.status}`)
      }
      
      return await response.json()
    } catch (error) {
      console.error('Error checking expiring subscriptions:', error)
      throw error
    }
  }
}