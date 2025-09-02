// src/services/statsService.js
import { apiService } from './apiService'

export const statsService = {
  // Get subscription statistics
  async getStats() {
    try {
      const response = await fetch('http://localhost:5000/api/subscriptions/stats')
      if (!response.ok) {
        throw new Error(`HTTP error! status: ${response.status}`)
      }
      return await response.json()
    } catch (error) {
      console.error('Error fetching stats:', error)
      throw error
    }
  }
}