using IntegralTest.Domain.Entities;
using IntegralTest.Infrastructure.Context;
using IntegralTest.Infrastructure.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace IntegralTest.Infrastructure.Repository
{
    public class UserRepository : IUserRepository
    {
        private readonly AppDbContext _context;
        private readonly IConfiguration _config;

        public UserRepository(AppDbContext ctx, IConfiguration config)
        {
            _context = ctx ?? throw new ArgumentNullException(nameof(ctx));
            _config = config ?? throw new ArgumentNullException(nameof(config));
        }

        public Task<User> CreateUser(User user)
        {
            _context.Users.Add(user);
            return _context.SaveChangesAsync().ContinueWith(t => user);
        }

        public Task<User> UpdateUser(int userId, User user)
        {
            try
            {
                _context.Entry(user).State = EntityState.Modified;
                return _context.SaveChangesAsync().ContinueWith(t => user);
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!UserExists(userId))
                {
                    throw new KeyNotFoundException($"User with ID {userId} not found.");
                }
                else
                {
                    throw;
                }
            }
        }

        private bool UserExists(int id)
        {
            return _context.Users.Any(e => e.UserId == id);
        }

        public Task<User> DeleteUser(int userId)
        {
            var user = _context.Users.Find(userId) ?? throw new KeyNotFoundException($"User with ID {userId} not found.");
            _context.Users.Remove(user);
            return _context.SaveChangesAsync().ContinueWith(t => user);
        }

        public Task<IEnumerable<User>> GetUserById(int userId)
        {
            var user = _context.Users.Where(u => u.UserId == userId).ToList();
            if (user == null || user.Count == 0)
            {
                throw new KeyNotFoundException($"User with ID {userId} not found.");
            }

            return Task.FromResult(user.AsEnumerable());
        }

        public Task<IEnumerable<User>> GetUsers()
        {
            var users = _context.Users.ToList();
            return Task.FromResult(users.AsEnumerable());
        }

        public async Task<object> LoginUser(User login)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Password == login.Password && u.Email == login.Email);
            if (user == null)
            {
                throw new UnauthorizedAccessException("Invalid user.");
            }
            var token = GenerateJwtToken(user.Role, user.Email, user.Name);
            return new
            {
                token
            };
        }

        private string GenerateJwtToken(string role, string email, string name)
        {
            var jwtKey = _config["Jwt:Key"];

            if (string.IsNullOrWhiteSpace(jwtKey))
            {
                throw new InvalidOperationException("La clave JWT no está configurada. Configure 'Jwt:Key' en la configuración.");
            }

            if (string.IsNullOrWhiteSpace(email))
            {
                throw new ArgumentException("El parámetro 'email' es obligatorio.", nameof(email));
            }

            var claims = new[]
            {
            new Claim(JwtRegisteredClaimNames.Sub, email),
            new Claim("role", role),
            new Claim("nameUser", name),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _config["Jwt:Issuer"],
                audience: _config["Jwt:Audience"],
                claims: claims,
                expires: DateTime.Now.AddHours(1),
                signingCredentials: creds);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
