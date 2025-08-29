using Datos.Administracion.UnidadDeTrabajo;
using Dominio.Administracion.Repositorio;
using Dominio.Entidades.Entidades;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
namespace Datos.Administracion.Repositorio
{
    public class RepositorioProducto : IRepositorioProducto
    {
        public bool EditarProducto(Producto producto)
        {
            try
            {
                using (var context = new ApplicationDbContext())
                {
                    var guardarProducto = context.Database.ExecuteSqlRaw($"SP_EditarProducto @Id, @TipoProducto"
                                                             , new SqlParameter("@Id", producto.Id)
                                                             , new SqlParameter("@TipoProducto", producto.TipoProducto));

                    return guardarProducto == 1 ? true : false;
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.ToString());
            }
        }

        public bool EliminarProducto(int id)
        {
            try
            {
                using (var context = new ApplicationDbContext())
                {
                    var Producto = context.Database.ExecuteSqlRaw($"SP_EliminarProductoPorId @Id"
                                                             , new SqlParameter("@Id", id));

                    return Producto == 1 ? true : false;
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.ToString());
            }
        }

        public Producto ObtenerProductoPorId(int id)
        {
            try
            {
                using (var context = new ApplicationDbContext())
                {
                    var infoProducto = context.Productos.FromSql($"SELECT * FROM Producto WHERE Id = {id}").FirstOrDefault();
                    return infoProducto;
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.ToString());
            }
        }

        public bool RegistrarProducto(Producto producto)
        {
            try
            {
                using (var context = new ApplicationDbContext())
                {
                    var guardarProducto = context.Database.ExecuteSqlRaw($"SP_GuardarProducto @TipoProducto"
                                                             , new SqlParameter("@TipoProducto", producto.TipoProducto));

                    return guardarProducto == 1 ? true : false;
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.ToString());
            }
        }

        List<Producto> IRepositorioProducto.ObtenerProductos()
        {
            try
            {
                using (var context = new ApplicationDbContext())
                {
                    var productos = context.Productos.FromSql<Producto>($"SP_ObtenerProductos").ToList();
                    return productos;
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.ToString());
            }
        }
    }
}
