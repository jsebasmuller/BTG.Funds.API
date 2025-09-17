using Moq;
using Xunit;
using FluentAssertions;
using MediatR;

namespace BTG.Funds.API.Tests.Application.Commands
{
    public class SubscribeToFundCommandHandlerTests
    {
        private readonly Mock<IClientRepository> _clientRepositoryMock;
        private readonly Mock<IFundRepository> _fundRepositoryMock;
        private readonly Mock<ITransactionRepository> _transactionRepositoryMock;
        private readonly Mock<IUnitOfWork> _unitOfWorkMock;
        private readonly Mock<IMediator> _mediatorMock;
        private readonly Mock<ILogger<SubscribeToFundCommandHandler>> _loggerMock;
        private readonly SubscribeToFundCommandHandler _handler;

        public SubscribeToFundCommandHandlerTests()
        {
            _clientRepositoryMock = new Mock<IClientRepository>();
            _fundRepositoryMock = new Mock<IFundRepository>();
            _transactionRepositoryMock = new Mock<ITransactionRepository>();
            _unitOfWorkMock = new Mock<IUnitOfWork>();
            _mediatorMock = new Mock<IMediator>();
            _loggerMock = new Mock<ILogger<SubscribeToFundCommandHandler>>();
            
            _handler = new SubscribeToFundCommandHandler(
                _clientRepositoryMock.Object,
                _fundRepositoryMock.Object,
                _transactionRepositoryMock.Object,
                _unitOfWorkMock.Object);
        }

        [Fact]
        public async Task Handle_WithValidRequest_ShouldReturnTransactionResponse()
        {
            // Arrange
            var client = new Client("client1", "John Doe", "john@email.com", "123456789", 100000m);
            var fund = new Fund(1, "Test Fund", 50000m, "FPV");
            var command = new SubscribeToFundCommand { ClientId = "client1", FundId = 1 };

            _clientRepositoryMock.Setup(x => x.GetByClientIdAsync("client1"))
                .ReturnsAsync(client);
            _fundRepositoryMock.Setup(x => x.GetByFundIdAsync(1))
                .ReturnsAsync(fund);
            _unitOfWorkMock.Setup(x => x.CommitAsync(It.IsAny<CancellationToken>()))
                .Returns(Task.CompletedTask);
            _transactionRepositoryMock.Setup(x => x.AddAsync(It.IsAny<Transaction>()))
                .Returns(Task.CompletedTask);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            result.Should().NotBeNull();
            result.Type.Should().Be(TransactionType.Subscription);
            result.Amount.Should().Be(50000m);
            result.ClientId.Should().Be("client1");
            result.FundId.Should().Be(1);
        }

        [Fact]
        public async Task Handle_WithInsufficientBalance_ShouldThrowException()
        {
            // Arrange
            var client = new Client("client1", "John Doe", "john@email.com", "123456789", 10000m);
            var fund = new Fund(1, "Test Fund", 50000m, "FPV");
            var command = new SubscribeToFundCommand { ClientId = "client1", FundId = 1 };

            _clientRepositoryMock.Setup(x => x.GetByClientIdAsync("client1"))
                .ReturnsAsync(client);
            _fundRepositoryMock.Setup(x => x.GetByFundIdAsync(1))
                .ReturnsAsync(fund);

            // Act & Assert
            await Assert.ThrowsAsync<InsufficientBalanceException>(() =>
                _handler.Handle(command, CancellationToken.None));
        }
    }
}