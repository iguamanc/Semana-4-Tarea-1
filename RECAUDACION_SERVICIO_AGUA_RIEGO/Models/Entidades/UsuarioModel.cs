using RECAUDACION_SERVICIO_AGUA_RIEGO.Models.Entidades.Base;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RECAUDACION_SERVICIO_AGUA_RIEGO.Models.Entidades
{
    [Table("Usuarios")]
    public class UsuarioModel:BaseModel
    {
        [EmailAddress(ErrorMessage = "El formato no de correo electronico")]
        [Required(ErrorMessage = "El campo es requerido")]
        public string Email { get; set; }
        [Required(ErrorMessage = "El campo es requerido")]
        public string Password { get; set; }
        [Required(ErrorMessage = "El campo es requerido")]
        public string ConfirmPassword { get; set; }

        [Required(ErrorMessage = "El campo es requerido")]
        [Display(Name = "Fecha Fin de Gestion")]
        public DateTime FechaFinalizacion { get; set; }

        [Required(ErrorMessage = "El campo es requerido")]
        public string Activo { get; set; }

    }
}
