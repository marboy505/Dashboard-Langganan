using SubscriptionDashboard.API.Models;

namespace SubscriptionDashboard.API.Services
{
    public interface ISubscriptionService
    {
        Task<IEnumerable<Subscription>> GetAllSubscriptionsAsync();
        Task<Subscription?> GetSubscriptionByIdAsync(int id);
        Task<Subscription> CreateSubscriptionAsync(Subscription subscription);
        Task<Subscription?> UpdateSubscriptionAsync(int id, Subscription subscription);
        Task<bool> DeleteSubscriptionAsync(int id);
    }
}