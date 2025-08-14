
namespace Repositories
{
    public interface IUserRepository
    {
        object GetUserByEmail(string email);
        bool ValidateUser(string email, string password);
    }
}
