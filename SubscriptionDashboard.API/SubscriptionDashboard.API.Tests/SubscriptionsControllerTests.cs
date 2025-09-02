using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SubscriptionDashboard.API.Controllers;
using SubscriptionDashboard.API.Data;
using SubscriptionDashboard.API.Models;
using SubscriptionDashboard.API.Services;

namespace SubscriptionDashboard.API.Tests
{
    public class SubscriptionsControllerTests
    {
        private readonly SubscriptionContext _context;
        private readonly SubscriptionsController _controller;
        private readonly SubscriptionService _service;

        public SubscriptionsControllerTests()
        {
            // Use in-memory database for testing
            var options = new DbContextOptionsBuilder<SubscriptionContext>()
                .UseInMemoryDatabase(databaseName: "SubscriptionTestDb")
                .Options;

            _context = new SubscriptionContext(options);
            _service = new SubscriptionService(_context);
            _controller = new SubscriptionsController(_service);
        }

        [Fact]
        public async Task GetSubscriptions_Returns_All_Subscriptions()
        {
            // Arrange
            _context.Subscriptions.AddRange(
                new Subscription { Id = 1, CompanyName = "Test Company 1", ServiceName = "Service 1", Category = "Category 1", Price = 100m, StartDate = DateTime.UtcNow, IsActive = true },
                new Subscription { Id = 2, CompanyName = "Test Company 2", ServiceName = "Service 2", Category = "Category 2", Price = 200m, StartDate = DateTime.UtcNow, IsActive = true }
            );
            await _context.SaveChangesAsync();

            // Act
            var result = await _controller.GetSubscriptions();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var subscriptions = Assert.IsAssignableFrom<IEnumerable<Subscription>>(okResult.Value);
            Assert.Equal(2, subscriptions.Count());
        }

        [Fact]
        public async Task GetSubscription_Returns_Subscription_When_Found()
        {
            // Arrange
            var subscription = new Subscription { Id = 1, CompanyName = "Test Company", ServiceName = "Test Service", Category = "Test Category", Price = 100m, StartDate = DateTime.UtcNow, IsActive = true };
            _context.Subscriptions.Add(subscription);
            await _context.SaveChangesAsync();

            // Act
            var result = await _controller.GetSubscription(1);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var returnedSubscription = Assert.IsType<Subscription>(okResult.Value);
            Assert.Equal("Test Company", returnedSubscription.CompanyName);
        }

        [Fact]
        public async Task GetSubscription_Returns_NotFound_When_Not_Exists()
        {
            // Act
            var result = await _controller.GetSubscription(999);

            // Assert
            Assert.IsType<NotFoundResult>(result.Result);
        }

        [Fact]
        public async Task CreateSubscription_Returns_Created_Subscription()
        {
            // Arrange
            var subscription = new Subscription { CompanyName = "New Company", ServiceName = "New Service", Category = "New Category", Price = 150m, StartDate = DateTime.UtcNow, IsActive = true };

            // Act
            var result = await _controller.PostSubscription(subscription);

            // Assert
            var createdAtActionResult = Assert.IsType<CreatedAtActionResult>(result.Result);
            var createdSubscription = Assert.IsType<Subscription>(createdAtActionResult.Value);
            Assert.Equal("New Company", createdSubscription.CompanyName);
            Assert.True(createdSubscription.Id > 0);
        }

        [Fact]
        public async Task UpdateSubscription_Returns_Updated_Subscription()
        {
            // Arrange
            var subscription = new Subscription { Id = 1, CompanyName = "Original Company", ServiceName = "Original Service", Category = "Original Category", Price = 100m, StartDate = DateTime.UtcNow, IsActive = true };
            _context.Subscriptions.Add(subscription);
            await _context.SaveChangesAsync();

            var updatedSubscription = new Subscription { Id = 1, CompanyName = "Updated Company", ServiceName = "Updated Service", Category = "Updated Category", Price = 200m, StartDate = DateTime.UtcNow, IsActive = false };

            // Act
            var result = await _controller.PutSubscription(1, updatedSubscription);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnedSubscription = Assert.IsType<Subscription>(okResult.Value);
            Assert.Equal("Updated Company", returnedSubscription.CompanyName);
            Assert.Equal(200m, returnedSubscription.Price);
            Assert.False(returnedSubscription.IsActive);
        }

        [Fact]
        public async Task DeleteSubscription_Returns_NoContent_When_Successful()
        {
            // Arrange
            var subscription = new Subscription { Id = 1, CompanyName = "Test Company", ServiceName = "Test Service", Category = "Test Category", Price = 100m, StartDate = DateTime.UtcNow, IsActive = true };
            _context.Subscriptions.Add(subscription);
            await _context.SaveChangesAsync();

            // Act
            var result = await _controller.DeleteSubscription(1);

            // Assert
            Assert.IsType<NoContentResult>(result);
            Assert.Null(await _context.Subscriptions.FindAsync(1));
        }

        [Fact]
        public async Task DeleteSubscription_Returns_NotFound_When_Not_Exists()
        {
            // Act
            var result = await _controller.DeleteSubscription(999);

            // Assert
            Assert.IsType<NotFoundResult>(result);
        }
    }
}