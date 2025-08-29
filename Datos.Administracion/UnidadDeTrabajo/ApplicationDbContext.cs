using Dominio.Entidades.Entidades;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Datos.Administracion.UnidadDeTrabajo
{
    public  class ApplicationDbContext: DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(@"Server=DESKTOP-KV41E5C;Database=Inventario;user id=sa;password=PruebA01;Encrypt=False");
        }

        public DbSet<Producto> Productos { get; set; }

        public DbSet<DescripcionProducto> DescripcionProductos { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Producto>().HasNoKey().ToView(null);
            modelBuilder.Entity<DescripcionProducto>().HasNoKey().ToView(null);
        }
    }
}
