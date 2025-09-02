namespace SubscriptionDashboard.API.Models
{
    public class WhatsAppNotification
    {
        public string To { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public int SubscriptionId { get; set; }
    }
    
    public class ExpiringSubscriptionCheck
    {
        public int DaysWarning { get; set; } = 30;
    }
}