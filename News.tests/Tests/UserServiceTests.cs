using Microsoft.EntityFrameworkCore;
using News.Application.Services;
using News.Data;
using News.Domain.Entities;
using Xunit;

namespace News.Tests
{
    public class UserServiceTests
    {
        private static AppDbContext CreateContext()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            return new AppDbContext(options);
        }

        [Fact]
        public void Login_ByEmail_ValidCredentials_ReturnsToken()
        {
            using var context = CreateContext();
            context.Users.Add(new User
            {
                Id = Guid.NewGuid(),
                Email = "admin@email.com",
                CpfCnpj = "12345678901",
                Senha = "123456",
                Ativo = true
            });
            context.SaveChanges();

            var service = new UserService(context);
            var token = service.Login("admin@email.com", "123456");

            Assert.NotNull(token);
        }

        [Fact]
        public void Login_ByCpf_ValidCredentials_ReturnsToken()
        {
            using var context = CreateContext();
            context.Users.Add(new User
            {
                Id = Guid.NewGuid(),
                Email = "admin@email.com",
                CpfCnpj = "12345678901",
                Senha = "123456",
                Ativo = true
            });
            context.SaveChanges();

            var service = new UserService(context);
            var token = service.Login("123.456.789-01", "123456");

            Assert.NotNull(token);
        }

        [Fact]
        public void Login_InactiveUser_ThrowsException()
        {
            using var context = CreateContext();
            context.Users.Add(new User
            {
                Id = Guid.NewGuid(),
                Email = "admin@email.com",
                CpfCnpj = "12345678901",
                Senha = "123456",
                Ativo = false
            });
            context.SaveChanges();

            var service = new UserService(context);
            Assert.Throws<Exception>(() => service.Login("admin@email.com", "123456"));
        }
    }

}
