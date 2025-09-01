using Microsoft.EntityFrameworkCore;
using RECAUDACION_SERVICIO_AGUA_RIEGO.Models.Entidades;
namespace RECAUDACION_SERVICIO_AGUA_RIEGO.Data
{
    public class DatosDbContext:DbContext
    {
        public DatosDbContext(DbContextOptions op) :base(op) { }
        public DbSet<ClientesModel> Clientes { get; set; }
        public DbSet<CatalogoServiciosModel> CatalogoServicios { get; set; }
        public DbSet<CatastroBienesModel> CatastroBien { get; set; }
        public DbSet<RecaudacionARModel> RecaudacionServicio { get; set; }
        public DbSet<UsuarioModel> Usuarios { get; set; }

    }
}
