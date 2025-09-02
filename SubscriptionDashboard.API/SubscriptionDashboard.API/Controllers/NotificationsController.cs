using Microsoft.AspNetCore.Mvc;
using SubscriptionDashboard.API.Models;
using SubscriptionDashboard.API.Services;

namespace SubscriptionDashboard.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class NotificationsController : ControllerBase
    {
        private readonly ISubscriptionService _subscriptionService;
        private readonly ILogger<NotificationsController> _logger;

        public NotificationsController(ISubscriptionService subscriptionService, ILogger<NotificationsController> logger)
        {
            _subscriptionService = subscriptionService;
            _logger = logger;
        }

        // POST: api/notifications/whatsapp
        [HttpPost("whatsapp")]
        public async Task<ActionResult> SendWhatsAppNotification(WhatsAppNotification notification)
        {
            try
            {
                // In a real implementation, you would integrate with a WhatsApp API service
                // For now, we'll just log the notification
                _logger.LogInformation($"Sending WhatsApp to {notification.To}: {notification.Message}");
                
                // Simulate API call delay
                await Task.Delay(1000);
                
                // Return success response
                return Ok(new { 
                    Success = true, 
                    Message = "Notification sent successfully",
                    Notification = notification
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error sending WhatsApp notification");
                return StatusCode(500, new { 
                    Success = false, 
                    Message = "Failed to send notification",
                    Error = ex.Message
                });
            }
        }

        // POST: api/notifications/check-expiring
        [HttpPost("check-expiring")]
        public async Task<ActionResult> CheckExpiringSubscriptions(ExpiringSubscriptionCheck check)
        {
            try
            {
                var allSubscriptions = await _subscriptionService.GetAllSubscriptionsAsync();
                var today = DateTime.UtcNow;
                
                var expiringSubscriptions = allSubscriptions.Where(s => 
                    s.IsActive && 
                    s.EndDate.HasValue && 
                    s.EndDate.Value >= today &&
                    s.EndDate.Value <= today.AddDays(check.DaysWarning)
                ).ToList();
                
                _logger.LogInformation($"Found {expiringSubscriptions.Count} subscriptions expiring within {check.DaysWarning} days");
                
                return Ok(new { 
                    Success = true,
                    Count = expiringSubscriptions.Count,
                    Subscriptions = expiringSubscriptions,
                    DaysWarning = check.DaysWarning
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error checking expiring subscriptions");
                return StatusCode(500, new { 
                    Success = false, 
                    Message = "Failed to check expiring subscriptions",
                    Error = ex.Message
                });
            }
        }
    }
}