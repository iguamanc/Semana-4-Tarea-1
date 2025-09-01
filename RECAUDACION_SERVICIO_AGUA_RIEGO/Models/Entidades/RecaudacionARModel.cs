using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using RECAUDACION_SERVICIO_AGUA_RIEGO.Models.Entidades.Base;

namespace RECAUDACION_SERVICIO_AGUA_RIEGO.Models.Entidades
{
    [Table("RecaudacionAR")]
    public class RecaudacionARModel:BaseModel
    {
        [Required(ErrorMessage = "El campo es requerido")]
        public int CatastroBienesModelId { get; set; }
        public CatastroBienesModel CatastroBienesModel { get; set; }

        [Required(ErrorMessage = "El campo es requerido")]
        public int Mes { get; set; }

        [Required(ErrorMessage = "El campo es requerido")]
        [Display(Name = "Año")]
        public int Anio { get; set; }

        [Required(ErrorMessage = "El campo es requerido")]
        public double Precio { get; set; }

        [Required(ErrorMessage = "El campo es requerido")]
        public int Cantidad { get; set; }

        [Required(ErrorMessage = "El campo es requerido")]
        public double Monto { get; set; }

        [Required(ErrorMessage = "El campo es requerido")]
        public string Estado { get; set; }
    }
}
