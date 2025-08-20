using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Security.Claims;
using Aplicacion.Models.ViewModels;
using Aplicacion.Services;

namespace Aplicacion.Pages.Auth
{
    public class LoginModel : PageModel
    {
        private readonly IAuthService _authService;

        public LoginModel(IAuthService authService)
        {
            _authService = authService;
        }

        [BindProperty]
        public LoginViewModel LoginViewModel { get; set; } = new();

        public string? ErrorMessage { get; set; }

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

            var employee = await _authService.LoginAsync(LoginViewModel.Email, LoginViewModel.Password);

            if (employee != null)
            {
                var claims = new List<Claim>
                {
                    new(ClaimTypes.Name, employee.FullName),
                    new(ClaimTypes.Email, employee.Email),
                    new(ClaimTypes.NameIdentifier, employee.Id.ToString()),
                    new("Position", employee.Position)
                };

                var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                var authProperties = new AuthenticationProperties
                {
                    IsPersistent = false, // Nunca persistir la sesión
                    ExpiresUtc = DateTimeOffset.UtcNow.AddMinutes(20) // Sesión corta de 20 minutos
                };

                await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, 
                    new ClaimsPrincipal(claimsIdentity), authProperties);

                return RedirectToPage("/Dashboard");
            }

            ErrorMessage = "Email o contraseña incorrectos";
            return Page();
        }
    }
}