using Datos.Administracion.UnidadDeTrabajo;
using Dominio.Administracion.Repositorio;
using Dominio.Entidades.Entidades;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Globalization;

namespace Datos.Administracion.Repositorio
{
    public class RepositorioDetalleProducto : IRepositorioDetalleProducto
    {
        public List<DescripcionProducto> ObtenerDetalleProductos()
        {
            try
            {
                using (var context = new ApplicationDbContext())
                {
                    var descProducto = context.DescripcionProductos.FromSql<DescripcionProducto>($"SP_ObtenerDescProductos").ToList();
                    return descProducto;
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.ToString());
            }
        }

        public bool EliminarDetalleProducto(int id)
        {
            try
            {
                using (var context = new ApplicationDbContext())
                {
                    var Producto = context.Database.ExecuteSqlRaw($"SP_EliminarDetalleProductoPorId @Id"
                                                             , new SqlParameter("@Id", id));

                    return Producto == 1 ? true : false;
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.ToString());
            }
        }

        public bool RegistraDetalleProducto(DescripcionProducto producto)
        {
            try
            {
                using (var context = new ApplicationDbContext())
                {
                    DateTime fecha;

                    // Parse explícito
                    fecha = DateTime.ParseExact(
                        producto.FechaS, "MM/dd/yyyy",CultureInfo.InvariantCulture
                    );
                    var guardarProducto = context.Database.ExecuteSqlRaw($"SP_GuardarDetalleProducto @NombreProducto, @Descripcion ,@FechaCreacion ,@FechaVencimiento,@ProductoId"
                                                             , new SqlParameter("@NombreProducto", producto.NombreProducto)
                                                             , new SqlParameter("@Descripcion", producto.Descripcion)
                                                             , new SqlParameter("@FechaCreacion", DateTime.Now)
                                                             , new SqlParameter("@FechaVencimiento", fecha)
                                                             , new SqlParameter("@ProductoId", producto.ProductoId));

                    return guardarProducto == 1 ? true : false;
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.ToString());
            }
        }
    }
}
