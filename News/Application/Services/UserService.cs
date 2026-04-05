using News.Application.Interface;
using News.Data;
using News.Domain.Entities;

namespace News.Application.Services
{
    public class UserService : IUserService
    {
        private readonly AppDbContext _context;

        public UserService(AppDbContext context)
        {
            _context = context;
        }

        public User Authenticate(string login, string password)
        {
            var normalizedLogin = (login ?? string.Empty).Trim();
            var normalizedCpfCnpj = NormalizeCpfCnpj(normalizedLogin);
            var normalizedEmail = normalizedLogin.ToLower();

            if (string.IsNullOrWhiteSpace(normalizedLogin) || string.IsNullOrWhiteSpace(password))
            {
                throw new Exception("Informe login e senha.");
            }

            var canUseCpfCnpj = normalizedCpfCnpj.Length == 11 || normalizedCpfCnpj.Length == 14;

            var user = _context.Users.FirstOrDefault(u =>
                (u.Email != null && u.Email.ToLower() == normalizedEmail) ||
                (canUseCpfCnpj && u.CpfCnpj != null &&
                 u.CpfCnpj
                    .Replace(".", string.Empty)
                    .Replace("-", string.Empty)
                    .Replace("/", string.Empty)
                    .Replace(" ", string.Empty)
                    .Replace("(", string.Empty)
                    .Replace(")", string.Empty) == normalizedCpfCnpj));

            if (user is null)
            {
                throw new Exception("Usuario nao encontrado.");
            }

            if (!user.Ativo)
            {
                throw new Exception("Usuario inativo.");
            }

            if (string.IsNullOrEmpty(user.Senha))
            {
                throw new Exception("Senha nao configurada. Contate o administrador.");
            }

            if (user.Senha != password)
            {
                throw new Exception("Credenciais invalidas.");
            }

            return user;
        }

        public string Login(string login, string password)
        {
            var user = Authenticate(login, password);
            return $"fake-jwt-token-{user.Id}";
        }

        private static string NormalizeCpfCnpj(string value)
        {
            return new string(value.Where(char.IsDigit).ToArray());
        }
    }

}
