using Microsoft.AspNetCore.Mvc;
using SubscriptionDashboard.API.Models;
using SubscriptionDashboard.API.Services;

namespace SubscriptionDashboard.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SubscriptionsController : ControllerBase
    {
        private readonly ISubscriptionService _subscriptionService;

        public SubscriptionsController(ISubscriptionService subscriptionService)
        {
            _subscriptionService = subscriptionService;
        }

        // GET: api/subscriptions
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Subscription>>> GetSubscriptions()
        {
            var subscriptions = await _subscriptionService.GetAllSubscriptionsAsync();
            return Ok(subscriptions);
        }

        // GET: api/subscriptions/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Subscription>> GetSubscription(int id)
        {
            var subscription = await _subscriptionService.GetSubscriptionByIdAsync(id);
            if (subscription == null)
            {
                return NotFound();
            }
            return Ok(subscription);
        }

        // POST: api/subscriptions
        [HttpPost]
        public async Task<ActionResult<Subscription>> PostSubscription(Subscription subscription)
        {
            var createdSubscription = await _subscriptionService.CreateSubscriptionAsync(subscription);
            return CreatedAtAction(nameof(GetSubscription), new { id = createdSubscription.Id }, createdSubscription);
        }

        // PUT: api/subscriptions/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutSubscription(int id, Subscription subscription)
        {
            var updatedSubscription = await _subscriptionService.UpdateSubscriptionAsync(id, subscription);
            if (updatedSubscription == null)
            {
                return NotFound();
            }
            return Ok(updatedSubscription);
        }

        // DELETE: api/subscriptions/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteSubscription(int id)
        {
            var result = await _subscriptionService.DeleteSubscriptionAsync(id);
            if (!result)
            {
                return NotFound();
            }
            return NoContent();
        }

        // GET: api/subscriptions/stats
        [HttpGet("stats")]
        public async Task<ActionResult<object>> GetSubscriptionStats()
        {
            var subscriptions = await _subscriptionService.GetAllSubscriptionsAsync();
            
            var stats = new
            {
                TotalSubscriptions = subscriptions.Count(),
                ActiveSubscriptions = subscriptions.Count(s => s.IsActive),
                InactiveSubscriptions = subscriptions.Count(s => !s.IsActive),
                ExpiringSoon = subscriptions.Count(s => s.IsActive && s.EndDate.HasValue && 
                    s.EndDate.Value <= DateTime.UtcNow.AddDays(30) && 
                    s.EndDate.Value >= DateTime.UtcNow),
                TotalMonthlyCost = subscriptions.Where(s => s.IsActive).Sum(s => s.Price),
                Categories = subscriptions
                    .GroupBy(s => s.Category)
                    .Select(g => new { Category = g.Key, Count = g.Count() })
                    .ToList()
            };

            return Ok(stats);
        }
    }
}