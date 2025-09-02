// src/services/whatsappService.js
export const whatsappService = {
  // Fungsi untuk mengirim notifikasi WhatsApp
  sendNotification(phoneNumber, message) {
    // Dalam implementasi nyata, ini akan menghubungi API WhatsApp
    // Untuk sekarang, kita hanya akan menampilkan di console
    console.log(`Sending WhatsApp to ${phoneNumber}: ${message}`)
    
    // Simulasi pengiriman notifikasi
    return new Promise((resolve) => {
      setTimeout(() => {
        resolve({ success: true, message: 'Notification sent successfully' })
      }, 1000)
    })
  },
  
  // Fungsi untuk memeriksa langganan yang akan habis
  checkExpiringSubscriptions(subscriptions) {
    const today = new Date()
    const warningPeriod = 30 // Hari sebelum kedaluwarsa untuk mengirim peringatan
    
    const expiringSoon = subscriptions.filter(sub => {
      if (!sub.isActive || !sub.endDate) return false
      
      const endDate = new Date(sub.endDate)
      const timeDiff = endDate.getTime() - today.getTime()
      const daysUntilExpiry = Math.ceil(timeDiff / (1000 * 3600 * 24))
      
      return daysUntilExpiry <= warningPeriod && daysUntilExpiry >= 0
    })
    
    return expiringSoon
  },
  
  // Fungsi untuk membuat pesan notifikasi
  createNotificationMessage(subscription) {
    const endDate = new Date(subscription.endDate)
    const daysUntilExpiry = Math.ceil((endDate.getTime() - new Date().getTime()) / (1000 * 3600 * 24))
    
    return `Reminder: Your subscription to ${subscription.companyName} - ${subscription.serviceName} ` +
           `will expire in ${daysUntilExpiry} days on ${endDate.toLocaleDateString()}. ` +
           `Please renew to avoid service interruption.`
  }
}