using Application.Service;
using Domain.Models;
using Infrastructure.Database;
using Infrastructure.Database.Repository;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TradePointLibrary.Models;
using Xunit;
using Assert = Xunit.Assert;

namespace TradePointServiceTests.Repository
{
    public class TradePointRepositoryTest
    {
        private TradePointContext CreateInMemoryContext()
        {
            var options = new DbContextOptionsBuilder<TradePointContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;
            var context = new TestTradePointContext(options);
            var existingIp = context.ИП.Find(Guid.Parse("0be51c33-cdf3-43cf-9d80-2e1cc9b0677f"));
            if (existingIp == null)
            {
                var testIp = new ИП()
                {
                    Id = Guid.Parse("0be51c33-cdf3-43cf-9d80-2e1cc9b0677f"),
                    INN = "333777222111",
                    LegalAddress = "Улица Пушкина дом Кукушкина",
                    Name = "ИП Пупкин"
                };

                var testTradePoint = new TradePoint()
                {
                    Id = Guid.Parse("7a7cac43-47bc-4672-8037-6213b8f9fff7"),
                    Address = "Улица Пушкина дом Кукушкина офис 1",
                    LegalId = Guid.Parse("0be51c33-cdf3-43cf-9d80-2e1cc9b0677f")
                };

                context.ИП.Add(testIp);
                context.TradePoints.Add(testTradePoint);
                context.SaveChanges();
            }

            return context;
        }
        private class TestTradePointContext : TradePointContext
        {
            public TestTradePointContext(DbContextOptions<TradePointContext> options) : base(options)
            {
            }

            protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
            {
                if (!optionsBuilder.IsConfigured)
                {
                    optionsBuilder.UseInMemoryDatabase(Guid.NewGuid().ToString());
                }
            }
        }

        [Fact]
        public async Task ReturnTestResultIsEqualsWithTestTradePoint()
        {
            // Arrange
            using var context = CreateInMemoryContext();
            var mockLogger = new Mock<ILogger<JSONService>>();

            var jsonService = new JSONService(mockLogger.Object);

            var repository = new TradePointRepository(context);

            // Act
            var result = await repository.GetAsync(Guid.Parse("0be51c33-cdf3-43cf-9d80-2e1cc9b0677f"));

            // Assert
            Assert.NotNull(result);
            Assert.Equal(Guid.Parse("0be51c33-cdf3-43cf-9d80-2e1cc9b0677f"), result.Id);
            Assert.NotNull(result.TradePoints);
            Assert.Single(result.TradePoints);
        }

        [Fact]
        public void SimpleTest_ShouldPass()
        {
            // Arrange
            var expected = 4;

            // Act
            var actual = 2 + 2;

            // Assert
            Assert.Equal(expected, actual);
        }

    }
}
