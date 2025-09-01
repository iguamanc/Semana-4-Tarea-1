namespace RECAUDACION_SERVICIO_AGUA_RIEGO.Models.Entidades
{
    using RECAUDACION_SERVICIO_AGUA_RIEGO.Models.Entidades.Base;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("CatalogoServicios")]
    public class CatalogoServiciosModel:BaseModel
    {
        [Required(ErrorMessage = "Campo Requerido")]
        [Display(Name = "Fuente de agua")]
        public string Nombres { get; set; }

        [Required(ErrorMessage = "Campo Requerido")]
        [Display(Name = "Unidad Medida")]
        public string UnidadMedida { get; set; }

        [Required(ErrorMessage = "Campo Requerido y formato decimal")]
        public double Precio { get; set; }

        [Required(ErrorMessage = "Campo Requerido")]
        [Display(Name = "Zona Geografica")] 
        public string ZonaGeografica { get; set; }

    }
}
