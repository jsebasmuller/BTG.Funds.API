using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace BTG.Funds.API.Tests
{
    public abstract class TestBase
    {
        protected Mock<ILogger<T>> CreateLoggerMock<T>()
        {
            return new Mock<ILogger<T>>();
        }

        protected void VerifyLog<T>(Mock<ILogger<T>> loggerMock, LogLevel level, string expectedMessage)
        {
            loggerMock.Verify(
                x => x.Log(
                    level,
                    It.IsAny<EventId>(),
                    It.Is<It.IsAnyType>((v, t) => v.ToString().Contains(expectedMessage)),
                    It.IsAny<Exception>(),
                    It.Is<Func<It.IsAnyType, Exception, string>>((v, t) => true)),
                Times.Once);
        }
    }
}