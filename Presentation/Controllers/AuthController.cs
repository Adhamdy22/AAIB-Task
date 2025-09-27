using System.Diagnostics;
using DTOS.Auth.Login;
using DTOS.Auth.Register;
using Microsoft.AspNetCore.Mvc;
using Services.Auth;


namespace Presentation.Controllers
{
    public class AuthController : Controller
    {
        
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            
            _authService = authService;
        }

        [HttpGet]
        public IActionResult Login(string? returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;
            return View();
        }


        [HttpGet]
        public IActionResult Register(string? returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginDTO loginDTO)
        {
            if (!ModelState.IsValid)
                return View(loginDTO);

            var result = await _authService.Login(loginDTO);

            if (!result.Success)
            {
                TempData["ErrorMessage"] = result.ErrorMessage ?? "Login failed.";
                return View(loginDTO);
            }

            if (result.Role == "Admin" && result.Success)
            {
                //TempData["SuccessMessage"] = "Login successful!";
                return RedirectToAction("CustomersList", "Customer");
            }

            TempData["ErrorMessage"] = result.ErrorMessage ?? "Login failed.";
            return RedirectToAction("Login", "Auth");
        }



        [HttpPost]
        public async Task<IActionResult> Register(RegisterDTO registerDTO)
        {
            if (!ModelState.IsValid)
                return View(registerDTO);

            var result = await _authService.Register(registerDTO);

            if (!result.Success)
            {
                TempData["ErrorMessage"] = result.ErrorMessage ?? "Register failed.";
                return View(registerDTO);
            }
            TempData["SuccessMessage"] = "You Registered successful!";
            return RedirectToAction("Login", "Auth");
           
        }








        //[ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        //public IActionResult Error()
        //{
        //    return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        //}
    }
}
