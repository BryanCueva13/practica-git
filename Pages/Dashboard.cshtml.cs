using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using Aplicacion.Data;
using System.Security.Claims;

namespace Aplicacion.Pages
{
    [Authorize]
    public class DashboardModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public DashboardModel(ApplicationDbContext context)
        {
            _context = context;
        }

        public string EmployeeName { get; set; } = string.Empty;
        public string Position { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;

        public async Task<IActionResult> OnGetAsync()
        {
            // Verificar si el usuario autenticado existe en la base de datos
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var userEmailClaim = User.FindFirstValue(ClaimTypes.Email);

            if (string.IsNullOrEmpty(userIdClaim) || string.IsNullOrEmpty(userEmailClaim))
            {
                // Si no hay claims válidos, cerrar sesión
                await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
                return RedirectToPage("/Auth/Login");
            }

            // Verificar si el empleado existe en la base de datos
            var employee = await _context.Employees
                .Where(e => e.Email == userEmailClaim && e.IsActive)
                .FirstOrDefaultAsync();

            if (employee == null)
            {
                // Si el empleado no existe o está inactivo, cerrar sesión automáticamente
                await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
                TempData["LogoutMessage"] = "Tu cuenta ya no existe en el sistema. Has sido desconectado automáticamente.";
                return RedirectToPage("/Auth/Login");
            }

            // Si el empleado existe, cargar sus datos
            EmployeeName = employee.FullName;
            Position = employee.Position;
            Email = employee.Email;

            return Page();
        }
    }
}