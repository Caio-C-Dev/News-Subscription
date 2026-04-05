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
        public void Authenticate_ByEmail_ValidCredentials_ReturnsUser()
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
            var user = service.Authenticate("admin@email.com", "123456");

            Assert.NotNull(user);
            Assert.Equal("admin@email.com", user.Email);
        }

        [Fact]
        public void Authenticate_ByCpf_ValidCredentials_ReturnsUser()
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
            var user = service.Authenticate("123.456.789-01", "123456");

            Assert.NotNull(user);
            Assert.Equal("12345678901", user.CpfCnpj);
        }

        [Fact]
        public void Authenticate_InactiveUser_ThrowsException()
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
            Assert.Throws<Exception>(() => service.Authenticate("admin@email.com", "123456"));
        }

        [Fact]
        public void Authenticate_InvalidCredentials_ThrowsException()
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
            Assert.Throws<Exception>(() => service.Authenticate("admin@email.com", "wrongpassword"));
        }

        [Fact]
        public void Authenticate_UserNotFound_ThrowsException()
        {
            using var context = CreateContext();

            var service = new UserService(context);
            Assert.Throws<Exception>(() => service.Authenticate("nonexistent@email.com", "123456"));
        }
    }

}
