using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Security.Claims;
using App.Services.Abstract;
using App.Models.DTO.Auth;

namespace ETicaret.Admin.Controllers
{
    public class AuthController : Controller
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    var loginRequest = new LoginRequestDto
                    {
                        Email = model.Email,
                        Password = model.Password
                    };

                    var result = await _authService.LoginAsync(loginRequest);

                    if (result.IsSuccess)
                    {
                        var loginResponse = result.Value;
                        
                        // Sadece Admin rolündeki kullanıcılar giriş yapabilir
                        if (loginResponse.User.Role != "Admin")
                        {
                            ModelState.AddModelError("", "Bu panele sadece Admin rolündeki kullanıcılar giriş yapabilir.");
                            return View(model);
                        }

                        var claims = new List<Claim>
                        {
                            new Claim(ClaimTypes.NameIdentifier, loginResponse.User.Id.ToString()),
                            new Claim(ClaimTypes.Name, $"{loginResponse.User.FirstName} {loginResponse.User.LastName}"),
                            new Claim(ClaimTypes.Email, loginResponse.User.Email),
                            new Claim(ClaimTypes.Role, loginResponse.User.Role),
                            new Claim("UserId", loginResponse.User.Id.ToString()),
                            new Claim("UserRole", loginResponse.User.Role)
                        };

                        var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                        var authProperties = new AuthenticationProperties
                        {
                            IsPersistent = model.RememberMe,
                            ExpiresUtc = DateTimeOffset.UtcNow.AddDays(30)
                        };

                        await HttpContext.SignInAsync(
                            CookieAuthenticationDefaults.AuthenticationScheme,
                            new ClaimsPrincipal(claimsIdentity),
                            authProperties);

                        Response.Cookies.Append("JWTToken", loginResponse.Token, new CookieOptions
                        {
                            HttpOnly = true,
                            Secure = true,
                            SameSite = SameSiteMode.Strict,
                            Expires = DateTime.UtcNow.AddDays(30)
                        });

                        TempData["SuccessMessage"] = "Başarıyla giriş yapıldı.";
                        return RedirectToAction("Index", "Home");
                    }
                    else
                    {
                        ModelState.AddModelError("", result.Errors.FirstOrDefault() ?? "Email veya şifre hatalı.");
                    }
                }
                return View(model);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Giriş sırasında bir hata oluştu. Lütfen tekrar deneyin.");
                return View(model);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            try
            {
                await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
                
                Response.Cookies.Delete("JWTToken");
                
                TempData["SuccessMessage"] = "Başarıyla çıkış yapıldı.";
                return RedirectToAction("Login");
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Çıkış sırasında bir hata oluştu.";
                return RedirectToAction("Login");
            }
        }

        public IActionResult AccessDenied()
        {
            return View();
        }
    }

    public class LoginViewModel
    {
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public bool RememberMe { get; set; }
    }
}
