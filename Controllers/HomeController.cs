using System.Diagnostics;
using Internet_Programciligi.Hubs;
using Internet_Programciligi.Mapping;
using Internet_Programciligi.Models;
using Internet_Programciligi.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;

namespace Internet_Programciligi.Controllers
{
    public class HomeController : Controller
    {
        private readonly UserManager<User> _userManager;
        private readonly SignInManager<User> _signInManager;
        private readonly IHubContext<AdminHub> _hub;
        private readonly AppMapper _mapper;

        public HomeController(
            UserManager<User> userManager,
            SignInManager<User> signInManager,
            IHubContext<AdminHub> hub,
            AppMapper mapper)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _hub = hub;
            _mapper = mapper;
        }

        private string TranslateIdentityErrors(IdentityResult result)
        {
            string message = "";
            foreach (var err in result.Errors)
            {
                if (err.Code == "DuplicateUserName")
                {
                    message = message + "Bu kullanıcı adı zaten kayıtlı. ";
                }
                else if (err.Code == "InvalidUserName")
                {
                    message = message + "Kullanıcı adı geçersiz karakter içeriyor (sadece harf ve rakam kullanınız). ";
                }
                else if (err.Code == "PasswordTooShort")
                {
                    message = message + "Şifre en az 4 karakter olmalıdır. ";
                }
                else
                {
                    message = message + "İşlem sırasında bir hata oluştu. ";
                }
            }
            return message;
        }

        [HttpGet]
        public IActionResult Index()
        {
            if (User.Identity.IsAuthenticated)
            {
                if (User.IsInRole("Admin"))
                {
                    return RedirectToAction("Index", "Admin");
                }
                if (User.IsInRole("Teacher"))
                {
                    return RedirectToAction("Index", "Teacher");
                }
                return RedirectToAction("Index", "Student");
            }
            return View(new LoginViewModel());
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View("Index", model);
            }

            var result = await _signInManager.PasswordSignInAsync(model.Username, model.Password, false, false);
            if (!result.Succeeded)
            {
                ViewBag.Error = "Kullanıcı adı veya şifre hatalı.";
                return View("Index", model);
            }

            var user = await _userManager.FindByNameAsync(model.Username);
            if (await _userManager.IsInRoleAsync(user, "Admin"))
            {
                return RedirectToAction("Index", "Admin");
            }
            if (await _userManager.IsInRoleAsync(user, "Teacher"))
            {
                return RedirectToAction("Index", "Teacher");
            }
            return RedirectToAction("Index", "Student");
        }

        [HttpGet]
        public IActionResult AdminLogin()
        {
            if (User.Identity.IsAuthenticated && User.IsInRole("Admin"))
            {
                return RedirectToAction("Index", "Admin");
            }
            return View(new LoginViewModel());
        }

        [HttpPost]
        public async Task<IActionResult> AdminLogin(LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.AdminError = "Kullanıcı adı ve şifre giriniz.";
                return View("AdminLogin", model);
            }

            var result = await _signInManager.PasswordSignInAsync(model.Username, model.Password, false, false);
            if (!result.Succeeded)
            {
                ViewBag.AdminError = "Yönetici kullanıcı adı veya şifre hatalı.";
                return View("AdminLogin", model);
            }

            var user = await _userManager.FindByNameAsync(model.Username);
            if (!await _userManager.IsInRoleAsync(user, "Admin"))
            {
                await _signInManager.SignOutAsync();
                ViewBag.AdminError = "Bu hesap yönetici yetkisine sahip değil.";
                return View("AdminLogin", model);
            }

            return RedirectToAction("Index", "Admin");
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View(new RegisterViewModel());
        }

        [HttpPost]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            string role = model.Role;
            if (role != "Student" && role != "Teacher")
            {
                role = "Student";
            }

            var user = _mapper.ToUser(model);

            var result = await _userManager.CreateAsync(user, model.Password);
            if (result.Succeeded)
            {
                await _userManager.AddToRoleAsync(user, role);
                await _hub.Clients.All.SendAsync("ReceiveNotification", "Yeni kayıt: " + user.FullName + " (" + RoleHelper.ToTurkish(role) + ")", DateTime.Now.ToString("HH:mm:ss"));
                await _hub.Clients.All.SendAsync("UpdateStats", "user", role);
                TempData["Success"] = "Kayıt başarılı. Giriş yapabilirsiniz.";
                return RedirectToAction("Index");
            }

            ViewBag.Error = TranslateIdentityErrors(result);
            return View(model);
        }

        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Index");
        }

        public IActionResult AccessDenied()
        {
            TempData["Error"] = "Bu sayfaya erişim yetkiniz yok.";
            return RedirectToAction("Index");
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
