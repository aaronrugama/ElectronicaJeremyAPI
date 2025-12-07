using Microsoft.EntityFrameworkCore;
using ElectronicaJeremyAPI.Models;

namespace ElectronicaJeremyAPI.Contexts
{
    public class ApplicationDBContext : DbContext
    {
        public ApplicationDBContext(DbContextOptions<ApplicationDBContext> options) : base(options)
        {
        }
        public DbSet<Usuarios> Usuarios { get; set; }
        public DbSet<Rol> Roles { get; set; }
        public DbSet<Reparacion> Reparaciones { get; set; }
        public DbSet<ConfigGanancias> ConfigGanancias { get; set; }
        public DbSet<Egreso> Egreso { get; set; }
        public DbSet<Ingreso> Ingresos { get; set; }
        public DbSet<Venta> Venta { get; set; }
        public DbSet<DetalleVenta> DetalleVentas { get; set; }
        public DbSet<Producto> Productos { get; set; }
        public DbSet<Reporte> Reporte { get; set; }
    }
}
