using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace TallerAutomotrizAuth.Datos.Entities
{
    public class ApplicationUser : IdentityUser
    {
        [Required]
        [StringLength(100)]
        public string NombreCompleto { get; set; } = string.Empty;

        public bool Activo { get; set; } = true;
    }    
}