using News.Domain.Entities;

namespace News.Application.Interface
{
    public interface IUserService
    {
        string Login(string login, string password);
        User Authenticate(string login, string password);
    }
}
