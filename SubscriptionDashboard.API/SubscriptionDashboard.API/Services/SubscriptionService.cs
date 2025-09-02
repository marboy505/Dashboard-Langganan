using Microsoft.EntityFrameworkCore;
using SubscriptionDashboard.API.Data;
using SubscriptionDashboard.API.Models;

namespace SubscriptionDashboard.API.Services
{
    public class SubscriptionService : ISubscriptionService
    {
        private readonly SubscriptionContext _context;

        public SubscriptionService(SubscriptionContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Subscription>> GetAllSubscriptionsAsync()
        {
            return await _context.Subscriptions.ToListAsync();
        }

        public async Task<Subscription?> GetSubscriptionByIdAsync(int id)
        {
            return await _context.Subscriptions.FindAsync(id);
        }

        public async Task<Subscription> CreateSubscriptionAsync(Subscription subscription)
        {
            subscription.CreatedAt = DateTime.UtcNow;
            subscription.UpdatedAt = DateTime.UtcNow;
            _context.Subscriptions.Add(subscription);
            await _context.SaveChangesAsync();
            return subscription;
        }

        public async Task<Subscription?> UpdateSubscriptionAsync(int id, Subscription subscription)
        {
            var existingSubscription = await _context.Subscriptions.FindAsync(id);
            if (existingSubscription == null)
                return null;

            existingSubscription.CompanyName = subscription.CompanyName;
            existingSubscription.ServiceName = subscription.ServiceName;
            existingSubscription.Category = subscription.Category;
            existingSubscription.Price = subscription.Price;
            existingSubscription.StartDate = subscription.StartDate;
            existingSubscription.EndDate = subscription.EndDate;
            existingSubscription.IsActive = subscription.IsActive;
            existingSubscription.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return existingSubscription;
        }

        public async Task<bool> DeleteSubscriptionAsync(int id)
        {
            var subscription = await _context.Subscriptions.FindAsync(id);
            if (subscription == null)
                return false;

            _context.Subscriptions.Remove(subscription);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}