using MediatR;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using YAffiliate.Application.Features.Auth.Commands;

namespace YAffiliate.MvcWebUI.Controllers
{
    public class AuthController : Controller
    {
        private readonly IMediator _mediator;
        private readonly IConfiguration _configuration;

        public AuthController(IMediator mediator, IConfiguration configuration)
        {
            _mediator = mediator;
            _configuration = configuration;
        }

        // GET: Login
        [HttpGet]
        public IActionResult Login()
        {
            ViewBag.SiteKey = _configuration["Captcha:SiteKey"];
            return View();
        }

        // POST: Login
        [HttpPost]
        public async Task<IActionResult> Login(LoginCommand loginCommand)
        {
            try
            {
                var ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";

                var command = new LoginCommand(loginCommand.Email, loginCommand.Password, loginCommand.CaptchaToken, ipAddress);
                var result = await _mediator.Send(command);

                // ---- REAL LOGIN (COOKIE + CLAIMS) ----
                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.Name, result.Email),
                    new Claim(ClaimTypes.Role, result.RoleName)
                };

                var identity = new ClaimsIdentity(claims, "MyCookieAuth");
                var principal = new ClaimsPrincipal(identity);

                await HttpContext.SignInAsync("MyCookieAuth", principal);

                return RedirectToAction("Index", "Dashboard");
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
                return View(loginCommand);
            }
        }

        // GET: Register
        [HttpGet]
        public async Task<IActionResult> Register(string? referralCode)
        {
            ViewBag.SiteKey = _configuration["Captcha:SiteKey"];
            ViewBag.ReferralCode = referralCode;
            return View();
        }

        // POST: Register
        [HttpPost]
        public async Task<IActionResult> Register(RegisterUserCommand registerUserCommand)
        {
            try
            {
                var ip = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";
                
                var command = new RegisterUserCommand(registerUserCommand.Email,
                    registerUserCommand.Password, registerUserCommand.CaptchaToken,
                    registerUserCommand.ReferralCode, ip);

                await _mediator.Send(command);

                return RedirectToAction("Login");
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;

                return View(registerUserCommand);
            }
        }

        [HttpPost]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync("MyCookieAuth");

            return RedirectToAction("Login", "Auth");
        }

        public IActionResult AccessDenied()
        {
            return View();
        }
    }
}
