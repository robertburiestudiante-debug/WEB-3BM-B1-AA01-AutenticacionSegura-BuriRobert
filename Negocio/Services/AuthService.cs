using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.WebUtilities;
using TallerAutomotrizAuth.Datos.Entities;
using TallerAutomotrizAuth.Negocio.DTOs;
using TallerAutomotrizAuth.Negocio.Interfaces;

namespace TallerAutomotrizAuth.Negocio.Services
{
    public class AuthService : IAuthService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly IEmailService _emailService;

        public AuthService(
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager,
            IEmailService emailService)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _emailService = emailService;
        }

        public async Task<(bool Exito, IEnumerable<string> Errores)> RegistrarClienteAsync(RegistroDto dto)
        {
            var existente = await _userManager.FindByEmailAsync(dto.Email);
            if (existente != null)
            {
                return (false, new[] { "El correo electrónico ya se encuentra registrado." });
            }

            var usuario = new ApplicationUser
            {
                UserName = dto.Email,
                Email = dto.Email,
                NombreCompleto = dto.NombreCompleto.Trim(),
                EmailConfirmed = true,
                Activo = true
            };

            var resultado = await _userManager.CreateAsync(usuario, dto.Password);
            if (!resultado.Succeeded)
            {
                return (false, resultado.Errors.Select(e => e.Description));
            }

            // Todo usuario registrado públicamente recibe exclusivamente el rol Cliente
            await _userManager.AddToRoleAsync(usuario, "Cliente");
            return (true, Array.Empty<string>());
        }

        public async Task<(bool Exito, string MensajeError)> LoginAsync(LoginDto dto)
        {
            var usuario = await _userManager.FindByEmailAsync(dto.Email);
            if (usuario == null)
            {
                return (false, "Correo o contraseña incorrectos.");
            }

            // Verifica contraseña y aplica bloqueo temporal tras intentos fallidos
            var check = await _signInManager.CheckPasswordSignInAsync(usuario, dto.Password, lockoutOnFailure: true);

            if (check.IsLockedOut)
            {
                return (false, "Cuenta bloqueada temporalmente por múltiples intentos fallidos. Intente de nuevo en 5 minutos.");
            }

            if (!check.Succeeded)
            {
                return (false, "Correo o contraseña incorrectos.");
            }

            if (!usuario.Activo)
            {
                return (false, "Esta cuenta está deshabilitada. Comuníquese con el administrador.");
            }

            await _signInManager.SignInAsync(usuario, isPersistent: dto.Recordarme);
            return (true, string.Empty);
        }

        public async Task LogoutAsync()
        {
            await _signInManager.SignOutAsync();
        }

        public async Task SolicitarRecuperacionAsync(string email, Func<string, string, string> generarUrlCallback)
        {
            var usuario = await _userManager.FindByEmailAsync(email);
            if (usuario == null || !usuario.Activo)
            {
                // No revelamos si el correo existe por seguridad
                return;
            }

            var token = await _userManager.GeneratePasswordResetTokenAsync(usuario);
            var tokenCodificado = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(token));
            var enlace = generarUrlCallback(usuario.Email!, tokenCodificado);

            var cuerpoHtml = $@"
                <div style='font-family: Arial, sans-serif; max-width: 600px; margin: auto; padding: 20px; border: 1px solid #ddd; border-radius: 8px;'>
                    <h2 style='color: #0d6efd;'>Recuperación de contraseña - Taller Automotriz</h2>
                    <p>Hola <strong>{usuario.NombreCompleto}</strong>,</p>
                    <p>Recibimos una solicitud para restablecer la contraseña de tu cuenta. Haz clic en el siguiente botón para crear una nueva:</p>
                    <p style='text-align: center; margin: 25px 0;'>
                        <a href='{enlace}' style='background-color: #0d6efd; color: #fff; padding: 12px 24px; text-decoration: none; border-radius: 5px; font-weight: bold;'>
                            Restablecer contraseña
                        </a>
                    </p>
                    <p style='color: #555; font-size: 13px;'>Este enlace caduca en <strong>15 minutos</strong> y solo puede utilizarse una vez. Si no solicitaste este cambio, ignora este mensaje.</p>
                </div>";

            await _emailService.EnviarCorreoAsync(
                usuario.Email!,
                "Restablecimiento de contraseña - Taller Automotriz",
                cuerpoHtml);
        }

        public async Task<(bool Exito, IEnumerable<string> Errores)> RestablecerContrasenaAsync(RestablecerContrasenaDto dto)
        {
            var usuario = await _userManager.FindByEmailAsync(dto.Email);
            if (usuario == null)
            {
                return (false, new[] { "No se pudo restablecer la contraseña. El enlace es inválido o ha expirado." });
            }

            string tokenDecodificado;
            try
            {
                var bytes = WebEncoders.Base64UrlDecode(dto.Token);
                tokenDecodificado = Encoding.UTF8.GetString(bytes);
            }
            catch
            {
                return (false, new[] { "El token de recuperación tiene un formato inválido." });
            }

            var resultado = await _userManager.ResetPasswordAsync(usuario, tokenDecodificado, dto.NuevaPassword);
            if (!resultado.Succeeded)
            {
                return (false, resultado.Errors.Select(e => e.Description));
            }

            return (true, Array.Empty<string>());
        }
    }
}