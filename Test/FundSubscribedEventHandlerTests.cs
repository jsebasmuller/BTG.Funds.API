using Moq;
using Xunit;

namespace BTG.Funds.API.Tests.Domain.Events
{
    public class FundSubscribedEventHandlerTests
    {
        private readonly Mock<INotificationService> _notificationServiceMock;
        private readonly Mock<IClientRepository> _clientRepositoryMock;
        private readonly Mock<IFundRepository> _fundRepositoryMock;
        private readonly Mock<ILogger<FundSubscribedEventHandler>> _loggerMock;
        private readonly FundSubscribedEventHandler _handler;

        public FundSubscribedEventHandlerTests()
        {
            _notificationServiceMock = new Mock<INotificationService>();
            _clientRepositoryMock = new Mock<IClientRepository>();
            _fundRepositoryMock = new Mock<IFundRepository>();
            _loggerMock = new Mock<ILogger<FundSubscribedEventHandler>>();
            
            _handler = new FundSubscribedEventHandler(
                _notificationServiceMock.Object,
                _clientRepositoryMock.Object,
                _fundRepositoryMock.Object);
        }

        [Fact]
        public async Task Handle_WithValidEvent_ShouldSendNotification()
        {
            // Arrange
            var client = new Client("client1", "John Doe", "john@email.com", "123456789", 50000m);
            var fund = new Fund(1, "Test Fund", 50000m, "FPV");
            var notificationEvent = new FundSubscribedEvent("client1", 1, "Test Fund", 50000m);

            _clientRepositoryMock.Setup(x => x.GetByClientIdAsync("client1"))
                .ReturnsAsync(client);
            _fundRepositoryMock.Setup(x => x.GetByFundIdAsync(1))
                .ReturnsAsync(fund);
            _notificationServiceMock.Setup(x => x.SendSubscriptionNotification(
                It.IsAny<Client>(), It.IsAny<Fund>(), It.IsAny<TransactionType>()))
                .Returns(Task.CompletedTask);

            // Act
            await _handler.Handle(notificationEvent, CancellationToken.None);

            // Assert
            _notificationServiceMock.Verify(x => x.SendSubscriptionNotification(
                client, fund, TransactionType.Subscription), Times.Once);
        }
    }
}