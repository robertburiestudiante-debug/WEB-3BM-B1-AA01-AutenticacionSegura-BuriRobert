using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TallerAutomotrizAuth.Negocio.DTOs;
using TallerAutomotrizAuth.Negocio.Interfaces;

namespace TallerAutomotrizAuth.Controllers
{
    public class AccountController : Controller
    {
        private readonly IAuthService _authService;

        public AccountController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpGet]
        [AllowAnonymous]
        public IActionResult Register()
        {
            if (User.Identity?.IsAuthenticated == true)
                return RedirectToAction("Index", "Home");

            return View();
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegistroDto dto)
        {
            if (!ModelState.IsValid)
                return View(dto);

            var (exito, errores) = await _authService.RegistrarClienteAsync(dto);
            if (!exito)
            {
                foreach (var error in errores)
                {
                    ModelState.AddModelError(string.Empty, error);
                }
                return View(dto);
            }

            TempData["MensajeExito"] = "Cuenta creada correctamente con rol Cliente. Ya puedes iniciar sesión.";
            return RedirectToAction(nameof(Login));
        }

        [HttpGet]
        [AllowAnonymous]
        public IActionResult Login(string? returnUrl = null)
        {
            if (User.Identity?.IsAuthenticated == true)
                return RedirectToAction("Index", "Home");

            ViewData["ReturnUrl"] = returnUrl;
            return View();
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginDto dto, string? returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;

            if (!ModelState.IsValid)
                return View(dto);

            var (exito, mensajeError) = await _authService.LoginAsync(dto);
            if (!exito)
            {
                ModelState.AddModelError(string.Empty, mensajeError);
                return View(dto);
            }

            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                return Redirect(returnUrl);

            return RedirectToAction("Index", "Home");
        }

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await _authService.LogoutAsync();
            TempData["MensajeInfo"] = "Sesión cerrada correctamente.";
            return RedirectToAction(nameof(Login));
        }

        [HttpGet]
        [AllowAnonymous]
        public IActionResult OlvideContrasena()
        {
            return View();
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> OlvideContrasena(OlvideContrasenaDto dto)
        {
            if (!ModelState.IsValid)
                return View(dto);

            await _authService.SolicitarRecuperacionAsync(dto.Email, (email, token) =>
                Url.Action(nameof(RestablecerContrasena), "Account", new { email, token }, Request.Scheme)!);

            TempData["MensajeInfo"] = "Si el correo está registrado en el sistema, recibirás un enlace real para restablecer tu contraseña.";
            return RedirectToAction(nameof(Login));
        }

        [HttpGet]
        [AllowAnonymous]
        public IActionResult RestablecerContrasena(string? email, string? token)
        {
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(token))
            {
                TempData["MensajeError"] = "El enlace de recuperación es inválido o está incompleto.";
                return RedirectToAction(nameof(Login));
            }

            var modelo = new RestablecerContrasenaDto
            {
                Email = email,
                Token = token
            };

            return View(modelo);
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RestablecerContrasena(RestablecerContrasenaDto dto)
        {
            if (!ModelState.IsValid)
                return View(dto);

            var (exito, errores) = await _authService.RestablecerContrasenaAsync(dto);
            if (!exito)
            {
                foreach (var error in errores)
                {
                    ModelState.AddModelError(string.Empty, error);
                }
                return View(dto);
            }

            TempData["MensajeExito"] = "Contraseña restablecida con éxito. Inicia sesión con tu nueva clave.";
            return RedirectToAction(nameof(Login));
        }

        [HttpGet]
        public IActionResult AccessDenied()
        {
            return View();
        }
    }
}