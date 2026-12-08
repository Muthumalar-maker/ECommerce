using ECommerce.Api.Data;
using ECommerce.Api.Models;
using ECommerce.Api.Repositories;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Tests.Integration;

public class OrderItemRepositoryTests
{
    [Fact]
    public async Task OrderItemLifecycle_UpdatesStockAndOrderTotalAtomically()
    {
        await using var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();

        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseSqlite(connection)
            .Options;

        await using (var setupContext = new ApplicationDbContext(options))
        {
            await setupContext.Database.EnsureCreatedAsync();

            var category = new Category
            {
                CategoryName = "Hardware",
                IsActive = true
            };
            var customer = new Customer
            {
                FullName = "Test Customer",
                Email = "integration@example.com",
                RegisteredAt = DateTime.UtcNow,
                IsActive = true
            };
            setupContext.Categories.Add(category);
            setupContext.Customers.Add(customer);
            await setupContext.SaveChangesAsync();

            var product = new Product
            {
                ProductName = "Test Product",
                Price = 25,
                StockQuantity = 10,
                CategoryId = category.CategoryId,
                IsActive = true
            };
            var order = new Order
            {
                CustomerId = customer.CustomerId,
                OrderDate = DateTime.UtcNow,
                OrderStatus = "Placed",
                PaymentStatus = "Pending",
                TotalAmount = 0
            };
            setupContext.Products.Add(product);
            setupContext.Orders.Add(order);
            await setupContext.SaveChangesAsync();
        }

        await using (var createContext = new ApplicationDbContext(options))
        {
            var repository = new OrderItemRepository(createContext);
            var item = await repository.CreateAsync(new OrderItem
            {
                OrderId = 1,
                ProductId = 1,
                Quantity = 2
            });

            Assert.Equal(50, item.Subtotal);
        }

        await using (var updateContext = new ApplicationDbContext(options))
        {
            var repository = new OrderItemRepository(updateContext);
            Assert.True(await repository.UpdateAsync(1, 5));
        }

        await using (var deleteContext = new ApplicationDbContext(options))
        {
            var repository = new OrderItemRepository(deleteContext);
            Assert.True(await repository.DeleteAsync(1));
        }

        await using var verificationContext = new ApplicationDbContext(options);
        var productAfterLifecycle = await verificationContext.Products.SingleAsync();
        var orderAfterLifecycle = await verificationContext.Orders.SingleAsync();

        Assert.Equal(10, productAfterLifecycle.StockQuantity);
        Assert.Equal(0, orderAfterLifecycle.TotalAmount);
    }
}
