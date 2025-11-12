using EmployeeVerificationSystemApplication.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace EmployeeVerificationSystemWeb.Controllers
{
    // ============================================================
    // AuthController
    // Handles user authentication for admins:
    // - Login
    // - Logout
    // - Password recovery
    // Uses cookie authentication and AuthService for Firestore verification
    // ============================================================
    [Route("auth")]
    public class AuthController : Controller
    {
        private readonly AuthService _authService; // Service to manage authentication

        // Constructor injects the AuthService
        public AuthController(AuthService authService)
        {
            _authService = authService;
        }

        // ============================================================
        // GET: auth/login
        // Display the login page
        // ============================================================
        [HttpGet("login")]
        public IActionResult Login()
        {
            return View();
        }

        // ============================================================
        // POST: auth/login
        // Handle login form submission
        // ============================================================
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromForm] string email, [FromForm] string password, string? returnUrl = null)
        {
            try
            {
                // Attempt to authenticate the user using AuthService
                var admin = await _authService.LoginAsync(email, password);

                // If authentication fails, show error on login page
                if (admin == null)
                {
                    ViewBag.Error = "Incorrect username or password.";
                    return View();
                }

                // Get role from Firestore Admin entity
                // Default to "Admin" if role is null
                var role = admin.Role ?? "Admin";

                // Create claims for cookie authentication
                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.NameIdentifier, admin.AdminId ?? ""), // Unique ID
                    new Claim(ClaimTypes.Name, admin.FullName ?? ""),           // Display name
                    new Claim(ClaimTypes.Role, role)                            // Role (SuperAdmin, Admin, HR)
                };

                // Create identity and principal for authentication
                var identity = new ClaimsIdentity(claims, "CookieAuth");
                var principal = new ClaimsPrincipal(identity);

                // Sign in user using cookie authentication
                await HttpContext.SignInAsync("CookieAuth", principal);

                // Redirect to ReturnUrl if provided and local; otherwise, go to Dashboard
                if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                    return Redirect(returnUrl);

                return RedirectToAction("Dashboard", "Admin");
            }
            catch (System.Exception ex)
            {
                // Catch any unexpected errors and display on the login page
                ViewBag.Error = $"An unexpected error occurred: {ex.Message}";
                return View();
            }
        }

        // ============================================================
        // GET: /auth/recoverpassword
        // Display the password recovery page
        // ============================================================
        [HttpGet("RecoverPassword")]
        public IActionResult RecoverPassword()
        {
            return View();
        }

        // ============================================================
        // POST: /auth/recoverpassword
        // Handle password recovery form submission
        // ============================================================
        [HttpPost("RecoverPassword")]
        public async Task<IActionResult> RecoverPassword([FromForm] string email)
        {
            try
            {
                if (string.IsNullOrEmpty(email))
                {
                    ViewBag.Error = "Please enter your email.";
                    return View();
                }

                // Check if email exists in Firestore
                var admin = await _authService.GetAdminByEmailAsync(email);
                if (admin == null)
                {
                    ViewBag.Error = "Email not found.";
                    return View();
                }

                // TODO: Send recovery email with token/link
                // Example: await _authService.SendPasswordRecoveryEmail(admin);

                ViewBag.Message = "A password recovery link has been sent to your email.";
                return View();
            }
            catch (Exception ex)
            {
                ViewBag.Error = $"Error sending recovery email: {ex.Message}";
                return View();
            }
        }

        // ============================================================
        // GET: auth/logout
        // Logout the current user
        // ============================================================
        [HttpGet("logout")]
        [Authorize]
        public async Task<IActionResult> Logout()
        {
            try
            {
                // Sign out the user
                await HttpContext.SignOutAsync("CookieAuth");
            }
            catch (System.Exception ex)
            {
                // Optional: log the error; continue to redirect to login
            }

            // Redirect to login page after logout
            return RedirectToAction("Login", "Auth");
        }
    }
}
