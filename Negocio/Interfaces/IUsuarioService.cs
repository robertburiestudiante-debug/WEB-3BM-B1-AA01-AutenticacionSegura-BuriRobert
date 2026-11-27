using TallerAutomotrizAuth.Negocio.DTOs;

namespace TallerAutomotrizAuth.Negocio.Interfaces
{
    public interface IUsuarioService
    {
        Task<PerfilDto?> ObtenerPerfilAsync(string userId);
        Task<(bool Exito, IEnumerable<string> Errores)> CambiarContrasenaAsync(string userId, CambiarContrasenaDto dto);
        Task<List<UsuarioAdminDto>> ListarUsuariosAsync();
        Task<(bool Exito, string Mensaje)> CambiarRolAsync(string targetUserId, string nuevoRol);
        Task<(bool Exito, string Mensaje)> AlternarEstadoAsync(string targetUserId);
    }
}