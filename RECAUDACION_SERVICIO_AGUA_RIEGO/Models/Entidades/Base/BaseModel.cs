namespace RECAUDACION_SERVICIO_AGUA_RIEGO.Models.Entidades.Base
{
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    public class BaseModel
    {

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        [Column(TypeName = "datetime2")]
        [Display(Name = "Fecha Creacion")]
        public DateTime Create_At { get; set; }

        [Column(TypeName = "datetime2")]
        [Display(Name = "Fecha Actualizacion")]
        public DateTime Update_At { get; set; }
        [Display(Name = "Se puede eliminar ?")]
        public bool isDelete { get; set; }

    }
}
