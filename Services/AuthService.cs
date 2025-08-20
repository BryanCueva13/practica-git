using Aplicacion.Data;
using Aplicacion.Models;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using System.Text;

namespace Aplicacion.Services
{
    public interface IAuthService
    {
        Task<bool> RegisterAsync(Employee employee);
        Task<Employee?> LoginAsync(string email, string password);
        Task<bool> EmailExistsAsync(string email);
    }

    public class AuthService : IAuthService
    {
        private readonly ApplicationDbContext _context;

        public AuthService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<bool> RegisterAsync(Employee employee)
        {
            try
            {
                // Check if email already exists
                if (await EmailExistsAsync(employee.Email))
                {
                    return false;
                }

                // Hash the password
                employee.Password = HashPassword(employee.Password);

                _context.Employees.Add(employee);
                await _context.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<Employee?> LoginAsync(string email, string password)
        {
            var employee = await _context.Employees
                .FirstOrDefaultAsync(e => e.Email == email && e.IsActive);

            if (employee != null && VerifyPassword(password, employee.Password))
            {
                return employee;
            }

            return null;
        }

        public async Task<bool> EmailExistsAsync(string email)
        {
            return await _context.Employees.AnyAsync(e => e.Email == email);
        }

        private string HashPassword(string password)
        {
            using var sha256 = SHA256.Create();
            var hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password + "SaltKey123"));
            return Convert.ToBase64String(hashedBytes);
        }

        private bool VerifyPassword(string password, string hashedPassword)
        {
            var hashOfInput = HashPassword(password);
            return hashOfInput == hashedPassword;
        }
    }
}