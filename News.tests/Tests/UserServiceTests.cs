using News.Application.Services;
using Xunit;

namespace News.Tests
{
    public class UserServiceTests
    {

        [Fact]
        public void Login_ValidCredentials_ReturnsToken()
        {
            var service = new UserService();
            var token = service.Login("admin@email.com", "123456");

            Assert.NotNull(token);
        }

        [Fact]
        public void Login_InvalidCredentials_ThrowsException()
        {
            var service = new UserService();
            Assert.Throws<Exception>(() => service.Login("admin@email.com", "wrongpassword"));
        }
    }

}
