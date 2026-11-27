using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using TallerAutomotrizAuth.Datos.Entities;
using TallerAutomotrizAuth.Negocio.DTOs;
using TallerAutomotrizAuth.Negocio.Interfaces;

namespace TallerAutomotrizAuth.Negocio.Services
{
    public class UsuarioService : IUsuarioService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;

        public UsuarioService(
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
        }

        public async Task<PerfilDto?> ObtenerPerfilAsync(string userId)
        {
            var usuario = await _userManager.FindByIdAsync(userId);
            if (usuario == null) return null;

            var roles = await _userManager.GetRolesAsync(usuario);
            return new PerfilDto
            {
                Id = usuario.Id,
                NombreCompleto = usuario.NombreCompleto,
                Email = usuario.Email ?? string.Empty,
                Rol = roles.FirstOrDefault() ?? "Cliente",
                Activo = usuario.Activo
            };
        }

        public async Task<(bool Exito, IEnumerable<string> Errores)> CambiarContrasenaAsync(string userId, CambiarContrasenaDto dto)
        {
            var usuario = await _userManager.FindByIdAsync(userId);
            if (usuario == null)
            {
                return (false, new[] { "Usuario no encontrado." });
            }

            var resultado = await _userManager.ChangePasswordAsync(usuario, dto.PasswordActual, dto.NuevaPassword);
            if (!resultado.Succeeded)
            {
                return (false, resultado.Errors.Select(e => e.Description));
            }

            await _signInManager.RefreshSignInAsync(usuario);
            return (true, Array.Empty<string>());
        }

        public async Task<List<UsuarioAdminDto>> ListarUsuariosAsync()
        {
            var usuarios = await _userManager.Users.OrderBy(u => u.NombreCompleto).ToListAsync();
            var lista = new List<UsuarioAdminDto>();

            foreach (var u in usuarios)
            {
                var roles = await _userManager.GetRolesAsync(u);
                lista.Add(new UsuarioAdminDto
                {
                    Id = u.Id,
                    NombreCompleto = u.NombreCompleto,
                    Email = u.Email ?? string.Empty,
                    Rol = roles.FirstOrDefault() ?? "Cliente",
                    Activo = u.Activo,
                    BloqueadoHasta = u.LockoutEnd
                });
            }

            return lista;
        }

        public async Task<(bool Exito, string Mensaje)> CambiarRolAsync(string targetUserId, string nuevoRol)
        {
            if (nuevoRol != "Administrador" && nuevoRol != "Cliente")
            {
                return (false, "Rol no válido.");
            }

            var usuario = await _userManager.FindByIdAsync(targetUserId);
            if (usuario == null) return (false, "Usuario no encontrado.");

            var rolesActuales = await _userManager.GetRolesAsync(usuario);
            var rolActual = rolesActuales.FirstOrDefault() ?? "Cliente";

            if (rolActual == nuevoRol)
            {
                return (true, "El usuario ya posee ese rol.");
            }

            // Proteger al último administrador activo
            if (rolActual == "Administrador" && nuevoRol == "Cliente")
            {
                var admins = await _userManager.GetUsersInRoleAsync("Administrador");
                var otrosAdminsActivos = admins.Count(a => a.Id != usuario.Id && a.Activo);
                if (otrosAdminsActivos == 0)
                {
                    return (false, "Operación bloqueada: no se puede quitar el rol al último administrador activo.");
                }
            }

            await _userManager.RemoveFromRolesAsync(usuario, rolesActuales);
            await _userManager.AddToRoleAsync(usuario, nuevoRol);
            await _userManager.UpdateSecurityStampAsync(usuario);

            return (true, $"Rol actualizado a {nuevoRol} correctamente.");
        }

        public async Task<(bool Exito, string Mensaje)> AlternarEstadoAsync(string targetUserId)
        {
            var usuario = await _userManager.FindByIdAsync(targetUserId);
            if (usuario == null) return (false, "Usuario no encontrado.");

            // Si se intenta deshabilitar a un administrador activo, verificar que quede al menos otro
            if (usuario.Activo && await _userManager.IsInRoleAsync(usuario, "Administrador"))
            {
                var admins = await _userManager.GetUsersInRoleAsync("Administrador");
                var otrosAdminsActivos = admins.Count(a => a.Id != usuario.Id && a.Activo);
                if (otrosAdminsActivos == 0)
                {
                    return (false, "Operación bloqueada: no se puede deshabilitar al último administrador activo.");
                }
            }

            usuario.Activo = !usuario.Activo;
            await _userManager.UpdateAsync(usuario);

            if (!usuario.Activo)
            {
                await _userManager.UpdateSecurityStampAsync(usuario);
            }

            return (true, usuario.Activo ? "Cuenta habilitada correctamente." : "Cuenta deshabilitada correctamente.");
        }
    }
}