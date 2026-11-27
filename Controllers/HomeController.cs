using System.Diagnostics;
using System.Security.Claims;
using Internet_Programciligi.Models;
using Internet_Programciligi.Repositories;
using Internet_Programciligi.ViewModels;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;

namespace Internet_Programciligi.Controllers
{
    public class HomeController(IRepository<User> userRepo) : Controller
    {
        private IActionResult RedirectByRole(string role) =>
            role == "Teacher"
                ? RedirectToAction("Index", "Teacher")
                : RedirectToAction("Index", "Student");

        [HttpGet]
        public IActionResult Index()
        {
            if (User.Identity?.IsAuthenticated == true)
            {
                var role = User.FindFirstValue(ClaimTypes.Role) ?? "";
                if (role is "Teacher" or "Student")
                    return RedirectByRole(role);
            }
            return View(new LoginViewModel());
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
                return View("Index", model);

            var user = userRepo.Query().FirstOrDefault(u => u.Username == model.Username && u.Password == model.Password);
            if (user == null)
            {
                ModelState.AddModelError("", "Kullanıcı adı veya şifre hatalı.");
                return View("Index", model);
            }

            var claims = new List<Claim>
            {
                new(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new(ClaimTypes.Name, user.FullName),
                new(ClaimTypes.Role, user.Role)
            };

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identity));

            return RedirectByRole(user.Role);
        }

        [HttpGet]
        public IActionResult Register()
        {
            if (User.Identity?.IsAuthenticated == true)
                return RedirectToAction("Index");

            return View(new RegisterViewModel());
        }

        [HttpPost]
        public IActionResult Register(RegisterViewModel model)
        {
            if (model.Role is not ("Teacher" or "Student"))
                ModelState.AddModelError("Role", "Geçerli bir rol seçiniz.");

            if (userRepo.Query().Any(u => u.Username == model.Username))
                ModelState.AddModelError("Username", "Bu kullanıcı adı zaten alınmış.");

            if (!ModelState.IsValid)
                return View(model);

            var user = new User
            {
                FullName = model.FullName.Trim(),
                Username = model.Username.Trim(),
                Password = model.Password,
                Role = model.Role
            };

            userRepo.Add(user);
            userRepo.Save();

            TempData["Success"] = "Kayıt başarılı. Giriş yapabilirsiniz.";
            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Index");
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
