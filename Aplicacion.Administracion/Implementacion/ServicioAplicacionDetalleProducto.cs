using Aplicacion.Administracion.Contratos;
using Dominio.Administracion.Repositorio;
using Dominio.Entidades.Entidades;

namespace Aplicacion.Administracion.Implementacion
{
    public class ServicioAplicacionDetalleProducto : IServicioAplicacionDetalleProducto
    {
        public readonly IRepositorioDetalleProducto _repositorioDetalleProducto;

        public ServicioAplicacionDetalleProducto(IRepositorioDetalleProducto repositorioDetalleProducto)
        {
            _repositorioDetalleProducto = repositorioDetalleProducto;
        }

        public List<DescripcionProducto> ObtenerDetalleProductos()
        {
            try
            {
                var productos = _repositorioDetalleProducto.ObtenerDetalleProductos();
                return productos;
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        public bool EliminarDetalleProducto(int id)
        {
            try
            {
                var resultDelete = _repositorioDetalleProducto.EliminarDetalleProducto(id);
                return resultDelete;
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
                var registroProducto = _repositorioDetalleProducto.RegistraDetalleProducto(producto);
                return registroProducto;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.ToString());
            }
        }

        //public bool EditarProducto(Producto producto)
        //{
        //    try
        //    {
        //        var editarProducto = _repositorioDetalleProducto.EditarProducto(producto);
        //        return editarProducto;
        //    }
        //    catch (Exception ex)
        //    {
        //        throw new Exception(ex.ToString());
        //    }
        //}



        //public Producto ObtenerProductoPorId(int id)
        //{
        //    try
        //    {
        //        var obtenerInfoLibro = _repositorioDetalleProducto.ObtenerProductoPorId(id);
        //        return obtenerInfoLibro;
        //    }
        //    catch (Exception ex)
        //    {
        //        throw new Exception(ex.ToString());
        //    }
        //}

    }
}
