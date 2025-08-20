using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Aplicacion.Data;

namespace Aplicacion.Pages.Admin
{
    public class ClearDataModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public ClearDataModel(ApplicationDbContext context)
        {
            _context = context;
        }

        public int EmployeeCount { get; set; }
        public string? Message { get; set; }
        public bool ShowConfirmation { get; set; }
        public bool DataCleared { get; set; }

        public void OnGet()
        {
            EmployeeCount = _context.Employees.Count();
        }

        public async Task<IActionResult> OnPostConfirmAsync()
        {
            ShowConfirmation = true;
            EmployeeCount = _context.Employees.Count();
            return Page();
        }

        public async Task<IActionResult> OnPostClearAsync()
        {
            try
            {
                var employees = _context.Employees.ToList();
                if (employees.Any())
                {
                    _context.Employees.RemoveRange(employees);
                    await _context.SaveChangesAsync();
                    Message = $"? Se eliminaron {employees.Count} empleados correctamente.";
                }
                else
                {
                    Message = "? La base de datos ya estaba vacía.";
                }
                
                EmployeeCount = 0;
                DataCleared = true;
                
                // Cerrar sesión de todos los usuarios autenticados
                await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
                
            }
            catch (Exception ex)
            {
                Message = $"? Error al eliminar datos: {ex.Message}";
                EmployeeCount = _context.Employees.Count();
            }

            return Page();
        }
    }
}