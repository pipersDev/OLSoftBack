using IntegralTest.Domain.Entities;

namespace IntegralTest.Application.Interfaces
{
    public interface IUser
    {
        Task<IEnumerable<User>> GetUsers();
        Task<IEnumerable<User>> GetUserById(int userId);
        Task<User> CreateUser(User user);
        Task<User> UpdateUser(int userId, User user);
        Task<User> DeleteUser(int userId);
        Task<object> LoginUser(User login);
    }
}
