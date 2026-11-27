using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TallerAutomotrizAuth.Negocio.DTOs;
using TallerAutomotrizAuth.Negocio.Interfaces;

namespace TallerAutomotrizAuth.Controllers
{
    [Authorize]
    public class PerfilController : Controller
    {
        private readonly IUsuarioService _usuarioService;

        public PerfilController(IUsuarioService usuarioService)
        {
            _usuarioService = usuarioService;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
                return RedirectToAction("Login", "Account");

            var perfil = await _usuarioService.ObtenerPerfilAsync(userId);
            if (perfil == null)
                return NotFound();

            return View(perfil);
        }

        [HttpGet]
        public IActionResult CambiarContrasena()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CambiarContrasena(CambiarContrasenaDto dto)
        {
            if (!ModelState.IsValid)
                return View(dto);

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
                return RedirectToAction("Login", "Account");

            var (exito, errores) = await _usuarioService.CambiarContrasenaAsync(userId, dto);
            if (!exito)
            {
                foreach (var error in errores)
                {
                    ModelState.AddModelError(string.Empty, error);
                }
                return View(dto);
            }

            TempData["MensajeExito"] = "Contraseña actualizada correctamente.";
            return RedirectToAction(nameof(Index));
        }
    }
}