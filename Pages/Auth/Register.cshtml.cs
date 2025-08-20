using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Aplicacion.Models.ViewModels;
using Aplicacion.Models;
using Aplicacion.Services;

namespace Aplicacion.Pages.Auth
{
    public class RegisterModel : PageModel
    {
        private readonly IAuthService _authService;

        public RegisterModel(IAuthService authService)
        {
            _authService = authService;
        }

        [BindProperty]
        public RegisterViewModel RegisterViewModel { get; set; } = new();

        public string? ErrorMessage { get; set; }
        public string? SuccessMessage { get; set; }

        public void OnGet()
        {
            // Check if user is already logged in
            if (User.Identity?.IsAuthenticated == true)
            {
                Response.Redirect("/Dashboard");
            }
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            // Check if email already exists
            if (await _authService.EmailExistsAsync(RegisterViewModel.Email))
            {
                ErrorMessage = "Ya existe un empleado registrado con este email";
                return Page();
            }

            // Create new employee
            var employee = new Employee
            {
                FirstName = RegisterViewModel.FirstName,
                LastName = RegisterViewModel.LastName,
                Email = RegisterViewModel.Email,
                Password = RegisterViewModel.Password,
                Phone = RegisterViewModel.Phone,
                Address = RegisterViewModel.Address,
                Position = RegisterViewModel.Position,
                Salary = RegisterViewModel.Salary,
                HireDate = DateTime.Now,
                IsActive = true
            };

            var result = await _authService.RegisterAsync(employee);

            if (result)
            {
                SuccessMessage = "Registro exitoso. Ahora puedes iniciar sesión.";
                // Clear the form
                RegisterViewModel = new RegisterViewModel();
                return Page();
            }

            ErrorMessage = "Error al registrar el empleado. Inténtalo nuevamente.";
            return Page();
        }
    }
}