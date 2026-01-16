using CastingCompany.Interface;
using CastingCompany.Models.ViewModels.Auth;
using CastingCompany.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace CastingCompany.Controllers
{
    public class AuthController : Controller
    {
        private readonly IApiService _service;
        private readonly TokenService _tokenService;
        public AuthController(IApiService service, TokenService tokenService)
        {
            _service = service;
            _tokenService = tokenService;
        }

        [HttpGet]
        public ActionResult Login()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Login(LoginViewModel model)
        {
            var response= await _service.PostAsync<LoginViewModel, AuthResponseViewModel>("api/auth/login", model);
            if (response != null)
            {
                _tokenService.SaveToken(response.Token);
                ViewBag.Username = HttpContext.Session.GetString("Username");
                return RedirectToAction("SelectRole","Auth");
            }
            else
            {
                ModelState.AddModelError("", "Login failed. Please try again.");
                return View(model);
            }
        }
        [HttpGet]
        public IActionResult SelectRole()
        {
            ViewBag.Username = HttpContext.Session.GetString("Username");
            return View();
        }

        [HttpGet]
        public IActionResult Register()
        { 
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Register(RegisterViewModel model)
        {
            var response = await _service.PostAsync<RegisterViewModel, object>("api/auth/register", model);
            if (response != null)
            {
                return RedirectToAction("Login", "Auth");
            }
            else
            {
                ModelState.AddModelError("", "Registration failed. Please try again.");
                return View(model);
            }

        }

        public ActionResult Logout()
        {
            _tokenService.ClearToken();
            return RedirectToAction("Login", "Auth");
        }

        [HttpGet]
        public IActionResult ForgetPassword()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ForgetPassword(ForgetPasswordViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            try
            {
                await _service.PostAsync<ForgetPasswordViewModel, object>("api/auth/forgetpassword", model);
                return RedirectToAction("Login", "Auth");
            }
            catch
            {
                ModelState.AddModelError("", "Invalid ForgetPassword credentials");
                return View(model);
            }
        }
    }
}
