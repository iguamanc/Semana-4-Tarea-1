using RECAUDACION_SERVICIO_AGUA_RIEGO.Models.Entidades.Base;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace RECAUDACION_SERVICIO_AGUA_RIEGO.Models.Entidades
{
    [Table("CatastroBienes")]
    public class CatastroBienesModel:BaseModel
    {

        [Display(Name = "ClienteId")]
        [ForeignKey("ClientesModel")]
        public int ClientesModelId { get; set; }
        public ClientesModel ClientesModel { get; set; }

        [Required]
        public double Metros2 { get; set; }
        public string Ubicacion { get; set;}

        [Display(Name = "CatalogoServiciosId")]
        [ForeignKey("CatalogoServiciosModel")]
        public int CatalogoServiciosId { get; set; }
        public CatalogoServiciosModel CatalogoServiciosModel { get; set; }

    }
}
