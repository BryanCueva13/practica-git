using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Aplicacion.Pages.Auth
{
    public class LogoutModel : PageModel
    {
        public async Task<IActionResult> OnGetAsync()
        {
            // Sign out immediately
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            
            // Add logout success message
            TempData["LogoutMessage"] = "Has cerrado sesión correctamente.";
            
            // Redirect to Login page after logout
            return RedirectToPage("/Auth/Login");
        }

        public async Task<IActionResult> OnPostAsync()
        {
            // Sign out immediately
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            
            // Add logout success message
            TempData["LogoutMessage"] = "Has cerrado sesión correctamente.";
            
            // Redirect to Login page after logout
            return RedirectToPage("/Auth/Login");
        }
    }
}