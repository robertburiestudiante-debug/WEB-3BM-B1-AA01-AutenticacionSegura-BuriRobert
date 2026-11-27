using TallerAutomotrizAuth.Negocio.DTOs;

namespace TallerAutomotrizAuth.Negocio.Interfaces
{
    public interface IAuthService
    {
        Task<(bool Exito, IEnumerable<string> Errores)> RegistrarClienteAsync(RegistroDto dto);
        Task<(bool Exito, string MensajeError)> LoginAsync(LoginDto dto);
        Task LogoutAsync();
        Task SolicitarRecuperacionAsync(string email, Func<string, string, string> generarUrlCallback);
        Task<(bool Exito, IEnumerable<string> Errores)> RestablecerContrasenaAsync(RestablecerContrasenaDto dto);
    }
}