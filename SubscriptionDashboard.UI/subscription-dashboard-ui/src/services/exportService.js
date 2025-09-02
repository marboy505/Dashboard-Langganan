// src/services/exportService.js
import { apiService } from './apiService'

export const exportService = {
  // Export subscriptions to CSV
  async exportToCSV() {
    try {
      const subscriptions = await apiService.getSubscriptions()
      
      // Create CSV content
      const headers = ['Company Name', 'Service Name', 'Category', 'Price', 'Start Date', 'End Date', 'Status']
      const rows = subscriptions.map(sub => [
        sub.companyName,
        sub.serviceName,
        sub.category,
        `$${sub.price.toFixed(2)}`,
        new Date(sub.startDate).toLocaleDateString(),
        sub.endDate ? new Date(sub.endDate).toLocaleDateString() : '',
        sub.isActive ? 'Active' : 'Inactive'
      ])
      
      // Combine headers and rows
      const csvContent = [
        headers.join(','),
        ...rows.map(row => row.join(','))
      ].join('\n')
      
      // Create blob and download
      const blob = new Blob([csvContent], { type: 'text/csv;charset=utf-8;' })
      const url = URL.createObjectURL(blob)
      const link = document.createElement('a')
      link.setAttribute('href', url)
      link.setAttribute('download', `subscriptions_${new Date().toISOString().slice(0, 10)}.csv`)
      link.style.visibility = 'hidden'
      document.body.appendChild(link)
      link.click()
      document.body.removeChild(link)
      
      return true
    } catch (error) {
      console.error('Error exporting to CSV:', error)
      throw error
    }
  },
  
  // Export subscriptions to JSON
  async exportToJSON() {
    try {
      const subscriptions = await apiService.getSubscriptions()
      
      // Create JSON content
      const jsonContent = JSON.stringify(subscriptions, null, 2)
      
      // Create blob and download
      const blob = new Blob([jsonContent], { type: 'application/json;charset=utf-8;' })
      const url = URL.createObjectURL(blob)
      const link = document.createElement('a')
      link.setAttribute('href', url)
      link.setAttribute('download', `subscriptions_${new Date().toISOString().slice(0, 10)}.json`)
      link.style.visibility = 'hidden'
      document.body.appendChild(link)
      link.click()
      document.body.removeChild(link)
      
      return true
    } catch (error) {
      console.error('Error exporting to JSON:', error)
      throw error
    }
  }
}