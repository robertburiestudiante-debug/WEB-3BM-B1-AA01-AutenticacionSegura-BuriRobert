using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TallerAutomotrizAuth.Negocio.Interfaces;

namespace TallerAutomotrizAuth.Controllers
{
    [Authorize(Roles = "Administrador")]
    public class AdminController : Controller
    {
        private readonly IUsuarioService _usuarioService;

        public AdminController(IUsuarioService usuarioService)
        {
            _usuarioService = usuarioService;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var usuarios = await _usuarioService.ListarUsuariosAsync();
            return View(usuarios);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CambiarRol(string id, string nuevoRol)
        {
            var (exito, mensaje) = await _usuarioService.CambiarRolAsync(id, nuevoRol);
            if (exito)
                TempData["MensajeExito"] = mensaje;
            else
                TempData["MensajeError"] = mensaje;

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AlternarEstado(string id)
        {
            var (exito, mensaje) = await _usuarioService.AlternarEstadoAsync(id);
            if (exito)
                TempData["MensajeExito"] = mensaje;
            else
                TempData["MensajeError"] = mensaje;

            return RedirectToAction(nameof(Index));
        }
    }
}