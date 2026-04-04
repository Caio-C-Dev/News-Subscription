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
        public void Login_InvalidEmail_ThrowsException()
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
            Assert.Throws<Exception>(() => service.Login("invalid@email.com", "123456"));
        }

        [Fact]
        public void Login_InvalidCpf_ThrowsException()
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
            Assert.Throws<Exception>(() => service.Login("99999999999", "123456"));
        }

        [Fact]
        public void Login_WrongPassword_ThrowsException()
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
            Assert.Throws<Exception>(() => service.Login("admin@email.com", "wrongpassword"));
        }

        [Fact]
        public void Login_EmptyLogin_ThrowsException()
        {
            using var context = CreateContext();
            var service = new UserService(context);
            Assert.Throws<Exception>(() => service.Login("", "123456"));
        }

        [Fact]
        public void Login_EmptyPassword_ThrowsException()
        {
            using var context = CreateContext();
            var service = new UserService(context);
            Assert.Throws<Exception>(() => service.Login("admin@email.com", ""));
        }

        [Fact]
        public void Login_NullLogin_ThrowsException()
        {
            using var context = CreateContext();
            var service = new UserService(context);
            Assert.Throws<Exception>(() => service.Login(null!, "123456"));
        }

        [Fact]
        public void Login_NullPassword_ThrowsException()
        {
            using var context = CreateContext();
            var service = new UserService(context);
            Assert.Throws<Exception>(() => service.Login("admin@email.com", null!));
        }

        [Fact]
        public void Login_CpfWithSpecialChars_ValidCredentials_ReturnsToken()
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
        public void Login_CpfWithParentheses_ValidCredentials_ReturnsToken()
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
            var token = service.Login("(123)45678901", "123456");

            Assert.NotNull(token);
        }

        [Fact]
        public void Login_CpfWithSpaces_ValidCredentials_ReturnsToken()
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
            var token = service.Login("123 456 789 01", "123456");

            Assert.NotNull(token);
        }

        [Fact]
        public void Login_CpfWithSlashes_ValidCredentials_ReturnsToken()
        {
            using var context = CreateContext();
            context.Users.Add(new User
            {
                Id = Guid.NewGuid(),
                Email = "admin@email.com",
                CpfCnpj = "12345678901234",
                Senha = "123456",
                Ativo = true
            });
            context.SaveChanges();

            var service = new UserService(context);
            var token = service.Login("12.345.678/9012-34", "123456");

            Assert.NotNull(token);
        }

        [Fact]
        public void Login_CpfTooShort_ThrowsException()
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
            Assert.Throws<Exception>(() => service.Login("12345", "123456"));
        }

        [Fact]
        public void Login_CpfTooLong_ThrowsException()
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
            Assert.Throws<Exception>(() => service.Login("123456789012345", "123456"));
        }

        [Fact]
        public void Login_UserWithEmptyPassword_ThrowsException()
        {
            using var context = CreateContext();
            context.Users.Add(new User
            {
                Id = Guid.NewGuid(),
                Email = "admin@email.com",
                CpfCnpj = "12345678901",
                Senha = string.Empty,
                Ativo = true
            });
            context.SaveChanges();

            var service = new UserService(context);
            Assert.Throws<Exception>(() => service.Login("admin@email.com", "123456"));
        }

        [Fact]
        public void Login_CaseInsensitiveEmail_ValidCredentials_ReturnsToken()
        {
            using var context = CreateContext();
            context.Users.Add(new User
            {
                Id = Guid.NewGuid(),
                Email = "Admin@Email.Com",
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
        public void Login_MultipleUsers_SameCpf_DifferentUsers()
        {
            using var context = CreateContext();
            context.Users.Add(new User
            {
                Id = Guid.NewGuid(),
                Email = "user1@email.com",
                CpfCnpj = "12345678901",
                Senha = "password1",
                Ativo = true
            });
            context.Users.Add(new User
            {
                Id = Guid.NewGuid(),
                Email = "user2@email.com",
                CpfCnpj = "12345678901",
                Senha = "password2",
                Ativo = true
            });
            context.SaveChanges();

            var service = new UserService(context);
            // Should find the first user (behavior depends on EF ordering)
            var token = service.Login("12345678901", "password1");

            Assert.NotNull(token);
        }
    }
}
