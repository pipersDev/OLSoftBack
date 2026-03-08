using System;
using IntegralTest.Application.Interfaces;
using IntegralTest.Domain.Entities;
using IntegralTest.Infrastructure.Interfaces;

namespace IntegralTest.Application.Services
{
    public class UserService : IUser
    {
        private readonly IUserRepository _IUser;

        public UserService(IUserRepository userService)
        {
            _IUser = userService ?? throw new ArgumentNullException(nameof(userService));
        }

        public Task<IEnumerable<User>> GetUsers()
        {
            return _IUser.GetUsers();
        }

        public Task<IEnumerable<User>> GetUserById(int userId)
        {
            return  _IUser.GetUserById(userId);
        }

        public Task<User> CreateUser(User user)
        {
            return  _IUser.CreateUser(user);
        }

        public Task<User> UpdateUser(int userId, User user)
        {
            return  _IUser.UpdateUser(userId, user);
        }

        public Task<User> DeleteUser(int userId)
        {
            return  _IUser.DeleteUser(userId);
        }

        public Task<object> LoginUser(User login)
        {
            return _IUser.LoginUser(login);
        }
    }
}
