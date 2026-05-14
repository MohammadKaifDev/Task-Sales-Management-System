using Xunit;
using Microsoft.EntityFrameworkCore;
using TaskSalesManagement.API.Data;
using TaskSalesManagement.API.Services;
using TaskSalesManagement.API.DTOs.Sale;
using TaskSalesManagement.API.Models;

namespace TaskSalesManagement.Tests.Services
{
    public class SaleServiceTests
    {
        private AppDbContext GetDbContext()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            return new AppDbContext(options);
        }

        private async Task SeedData(AppDbContext context)
        {
            context.Employees.Add(new Employee
            {
                EmployeeId = 1,
                Name = "Test Employee",
                IsActive = true
            });

            await context.SaveChangesAsync();
        }

        [Fact]
        public async Task CreateSale_Should_Create_Sale()
        {
            var context = GetDbContext();
            await SeedData(context);

            var service = new SaleService(context);

            var dto = new CreateSaleDto
            {
                ProductName = "Laptop",
                Quantity = 2,
                UnitPrice = 1000,
                DiscountPercent = 10,
                SaleDate = DateTime.UtcNow,
                EmployeeId = 1
            };

            var result = await service.CreateSaleAsync(dto);

            Assert.NotNull(result);
            Assert.Equal("Laptop", result.ProductName);
            Assert.Equal(1800, result.TotalAmount);
        }

        [Fact]
        public async Task GetSaleById_Should_Return_Sale()
        {
            var context = GetDbContext();
            await SeedData(context);

            var service = new SaleService(context);

            var created = await service.CreateSaleAsync(new CreateSaleDto
            {
                ProductName = "Mouse",
                Quantity = 1,
                UnitPrice = 500,
                DiscountPercent = 0,
                SaleDate = DateTime.UtcNow,
                EmployeeId = 1
            });

            var result = await service.GetSaleByIdAsync(created.SaleId);

            Assert.NotNull(result);
            Assert.Equal("Mouse", result.ProductName);
        }

        [Fact]
        public async Task GetSaleById_Should_Return_Null()
        {
            var context = GetDbContext();
            var service = new SaleService(context);

            var result = await service.GetSaleByIdAsync(999);

            Assert.Null(result);
        }

        [Fact]
        public async Task DeleteSale_Should_Work()
        {
            var context = GetDbContext();
            await SeedData(context);

            var service = new SaleService(context);

            var created = await service.CreateSaleAsync(new CreateSaleDto
            {
                ProductName = "Keyboard",
                Quantity = 1,
                UnitPrice = 200,
                DiscountPercent = 0,
                SaleDate = DateTime.UtcNow,
                EmployeeId = 1
            });

            var result = await service.DeleteSaleAsync(created.SaleId);

            Assert.True(result);
        }

        [Fact]
        public async Task EmployeeExists_Should_Return_True()
        {
            var context = GetDbContext();
            await SeedData(context);

            var service = new SaleService(context);

            var exists = await service.EmployeeExistsAsync(1);

            Assert.True(exists);
        }
    }
}