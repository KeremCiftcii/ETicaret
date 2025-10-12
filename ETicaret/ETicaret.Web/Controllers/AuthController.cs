using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Security.Claims;
using ETicaret.Web.ViewModels;
using App.Services.Abstract;
using App.Models.DTO.Auth;

namespace ETicaret.Web.Controllers
{
    /// <summary>
    /// Kullanıcı kimlik doğrulama işlemlerini yöneten controller
    /// </summary>
    public class AuthController : Controller
    {
        // Kimlik doğrulama işlemleri için servis interface'i
        private readonly IAuthService _authService;

        /// <summary>
        /// AuthController constructor'ı - dependency injection ile IAuthService alır
        /// </summary>
        /// <param name="authService">Kimlik doğrulama servisi</param>
        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        /// <summary>
        /// Kullanıcı kayıt sayfasını gösterir (GET)
        /// </summary>
        /// <returns>Kayıt formu view'ı</returns>
        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        /// <summary>
        /// Kullanıcı kayıt işlemini gerçekleştirir (POST)
        /// </summary>
        /// <param name="model">Kayıt form verileri</param>
        /// <returns>Kayıt sonucu</returns>
        [HttpPost]
        [ValidateAntiForgeryToken] // CSRF koruması için
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            try
            {
                // Model validasyonu başarılı ise işleme devam et
                if (ModelState.IsValid)
                {
                    // ViewModel'i DTO'ya dönüştür
                    var registerRequest = new RegisterRequestDto
                    {
                        Email = model.Email,
                        FirstName = model.FirstName,
                        LastName = model.LastName,
                        Password = model.Password
                    };

                    // AuthService üzerinden kayıt işlemini gerçekleştir
                    var result = await _authService.RegisterAsync(registerRequest);

                    // Kayıt başarılı ise başarı mesajı göster ve login sayfasına yönlendir
                    if (result.IsSuccess)
                    {
                        TempData["SuccessMessage"] = "Kayıt başarıyla tamamlandı. Şimdi giriş yapabilirsiniz.";
                        return RedirectToAction("Login");
                    }
                    else
                    {
                        // Kayıt başarısız ise hata mesajını göster
                        ModelState.AddModelError("", result.Errors.FirstOrDefault() ?? "Kayıt sırasında bir hata oluştu.");
                    }
                }
                return View(model);
            }
            catch (Exception ex)
            {
                // Beklenmeyen hatalar için genel hata mesajı göster
                ModelState.AddModelError("", "Kayıt sırasında bir hata oluştu. Lütfen tekrar deneyin.");
                return View(model);
            }
        }

        /// <summary>
        /// Kullanıcı giriş sayfasını gösterir (GET)
        /// </summary>
        /// <returns>Giriş formu view'ı</returns>
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        /// <summary>
        /// Kullanıcı giriş işlemini gerçekleştirir (POST)
        /// </summary>
        /// <param name="model">Giriş form verileri</param>
        /// <returns>Giriş sonucu (başarılı ise ana sayfaya yönlendirir)</returns>
        [HttpPost]
        [ValidateAntiForgeryToken] // CSRF koruması için
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            try
            {
                // Model validasyonu başarılı ise işleme devam et
                if (ModelState.IsValid)
                {
                    // ViewModel'i DTO'ya dönüştür
                    var loginRequest = new LoginRequestDto
                    {
                        Email = model.Email,
                        Password = model.Password
                    };

                    // AuthService üzerinden giriş işlemini gerçekleştir
                    var result = await _authService.LoginAsync(loginRequest);

                    // Giriş başarılı ise kullanıcıyı sisteme dahil et
                    if (result.IsSuccess)
                    {
                        var loginResponse = result.Value;
                        
                        // JWT token'dan kullanıcı bilgilerini al ve Claims oluştur
                        var claims = new List<Claim>
                        {
                            new Claim(ClaimTypes.NameIdentifier, loginResponse.User.Id.ToString()), // Kullanıcı ID'si
                            new Claim(ClaimTypes.Name, $"{loginResponse.User.FirstName} {loginResponse.User.LastName}"), // Tam ad
                            new Claim(ClaimTypes.Email, loginResponse.User.Email), // Email
                            new Claim(ClaimTypes.Role, loginResponse.User.Role), // Rol (Buyer, Seller, Admin)
                            new Claim("UserId", loginResponse.User.Id.ToString()), // Özel claim - kullanıcı ID'si
                            new Claim("UserRole", loginResponse.User.Role) // Özel claim - kullanıcı rolü
                        };

                        // Claims'leri kullanarak kimlik oluştur
                        var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                        // Kimlik doğrulama özelliklerini ayarla
                        var authProperties = new AuthenticationProperties
                        {
                            IsPersistent = model.RememberMe, // "Beni hatırla" seçeneği
                            ExpiresUtc = DateTimeOffset.UtcNow.AddDays(30) // 30 gün geçerli
                        };

                        // Kullanıcıyı sisteme giriş yap (cookie authentication)
                        await HttpContext.SignInAsync(
                            CookieAuthenticationDefaults.AuthenticationScheme,
                            new ClaimsPrincipal(claimsIdentity),
                            authProperties);

                        // JWT token'ı güvenli cookie olarak kaydet (API istekleri için)
                        Response.Cookies.Append("JWTToken", loginResponse.Token, new CookieOptions
                        {
                            HttpOnly = true, // JavaScript'ten erişilemez
                            Secure = true, // Sadece HTTPS üzerinden
                            SameSite = SameSiteMode.Strict, // CSRF koruması
                            Expires = DateTime.UtcNow.AddDays(30) // 30 gün geçerli
                        });

                        // Başarı mesajı göster ve ana sayfaya yönlendir
                        TempData["SuccessMessage"] = "Başarıyla giriş yapıldı.";
                        return RedirectToAction("Index", "Home");
                    }
                    else
                    {
                        // Giriş başarısız ise hata mesajını göster
                        ModelState.AddModelError("", result.Errors.FirstOrDefault() ?? "Email veya şifre hatalı.");
                    }
                }
                return View(model);
            }
            catch (Exception ex)
            {
                // Beklenmeyen hatalar için genel hata mesajı göster
                ModelState.AddModelError("", "Giriş sırasında bir hata oluştu. Lütfen tekrar deneyin.");
                return View(model);
            }
        }

        /// <summary>
        /// Şifre sıfırlama sayfasını gösterir (GET)
        /// </summary>
        /// <returns>Şifre sıfırlama bilgi mesajı</returns>
        [HttpGet]
        public IActionResult ForgotPassword()
        {
            ViewBag.Message = "Şifre sıfırlama özelliği yakında eklenecektir.";
            return View();
        }

        /// <summary>
        /// Kullanıcı çıkış işlemini gerçekleştirir (POST)
        /// </summary>
        /// <returns>Çıkış sonucu (ana sayfaya yönlendirir)</returns>
        [HttpPost]
        [ValidateAntiForgeryToken] // CSRF koruması için
        public async Task<IActionResult> Logout()
        {
            try
            {
                // Kullanıcıyı sistemden çıkar (cookie authentication)
                await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
                
                // JWT token cookie'sini sil
                Response.Cookies.Delete("JWTToken");
                
                // Başarı mesajı göster ve ana sayfaya yönlendir
                TempData["SuccessMessage"] = "Başarıyla çıkış yapıldı.";
                return RedirectToAction("Index", "Home");
            }
            catch (Exception ex)
            {
                // Beklenmeyen hatalar için genel hata mesajı göster
                TempData["ErrorMessage"] = "Çıkış sırasında bir hata oluştu.";
                return RedirectToAction("Index", "Home");
            }
        }

        /// <summary>
        /// Yetki hatası sayfasını gösterir
        /// </summary>
        /// <returns>Yetki hatası view'ı</returns>
        public IActionResult AccessDenied()
        {
            return View();
        }
    }
}
