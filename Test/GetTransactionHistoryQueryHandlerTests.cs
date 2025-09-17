using Moq;
using Xunit;
using FluentAssertions;

namespace BTG.Funds.API.Tests.Application.Queries
{
    public class GetTransactionHistoryQueryHandlerTests
    {
        private readonly Mock<ITransactionRepository> _transactionRepositoryMock;
        private readonly Mock<ILogger<GetTransactionHistoryQueryHandler>> _loggerMock;
        private readonly GetTransactionHistoryQueryHandler _handler;

        public GetTransactionHistoryQueryHandlerTests()
        {
            _transactionRepositoryMock = new Mock<ITransactionRepository>();
            _loggerMock = new Mock<ILogger<GetTransactionHistoryQueryHandler>>();
            
            _handler = new GetTransactionHistoryQueryHandler(
                _transactionRepositoryMock.Object
            );
        }

        [Fact]
        public async Task Handle_WithValidClientId_ShouldReturnTransactionList()
        {
            // Arrange
            var transactions = new List<Transaction>
            {
                new Transaction("client1", 1, "Test Fund", TransactionType.Subscription, 50000m),
                new Transaction("client1", 2, "Another Fund", TransactionType.Cancellation, 75000m)
            };

            var query = new GetTransactionHistoryQuery { ClientId = "client1" };

            _transactionRepositoryMock.Setup(x => x.GetByClientIdAsync("client1"))
                .ReturnsAsync(transactions);

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            result.Should().NotBeNull();
            result.Should().HaveCount(2);
            result.Should().Contain(t => t.FundId == 1 && t.Type == TransactionType.Subscription);
            result.Should().Contain(t => t.FundId == 2 && t.Type == TransactionType.Cancellation);
        }

        [Fact]
        public async Task Handle_WithNoTransactions_ShouldReturnEmptyList()
        {
            // Arrange
            var query = new GetTransactionHistoryQuery { ClientId = "client1" };

            _transactionRepositoryMock.Setup(x => x.GetByClientIdAsync("client1"))
                .ReturnsAsync(new List<Transaction>());

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            result.Should().NotBeNull();
            result.Should().BeEmpty();
        }
    }
}