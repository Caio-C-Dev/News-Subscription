using News.Application.Services.Interface;

namespace News.Application.Services
{
    public class UserService : IUserService
    {
        public string Login(string email, string password)
        {
            if (email != "admin@email.com" || password != "123456")
                throw new Exception("Invalid email or password");
            return "fake-jwt-token";
        }
    }

}
