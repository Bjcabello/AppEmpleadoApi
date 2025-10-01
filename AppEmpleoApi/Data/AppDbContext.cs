using Microsoft.EntityFrameworkCore;
using AppEmpleoApi.Models;
using System.Data;
using System.Data.SqlClient;

namespace AppEmpleoApi.Data
{
    public class AppDbContext: DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base( options) 
        {
        
        }
        public DbSet<Empleado> Empleados { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Empleado>(tb => {
                tb.HasKey(col => col.IdEmpleado);
                tb.Property(col => col.IdEmpleado)
                .UseIdentityColumn()
                .ValueGeneratedOnAdd();

                tb.Property(col => col.NombreCompleto).HasMaxLength(50).IsRequired();
                tb.Property(col => col.Correo).HasMaxLength(50).IsRequired();
                tb.Property(col => col.Sueldo).HasColumnType("decimal(10,2)").IsRequired();
                tb.Property(col => col.FechaContrato).IsRequired();

            });
            modelBuilder.Entity<Empleado>().ToTable("Empleado");
        }
        
    }
}
