using Aplicacion.Administracion.Contratos;
using Dominio.Administracion.Repositorio;
using Dominio.Entidades.Entidades;

namespace Aplicacion.Administracion.Implementacion
{
    public class ServicioAplicacionProducto : IServicioAplicacionProducto
    {
        public readonly IRepositorioProducto _repositorioProducto;

        public ServicioAplicacionProducto(IRepositorioProducto repositorioProducto)
        {
            _repositorioProducto = repositorioProducto;
        }

        public bool EditarProducto(Producto producto)
        {
            try
            {
                var editarProducto = _repositorioProducto.EditarProducto(producto);
                return editarProducto;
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
                var resultDelete = _repositorioProducto.EliminarProducto(id);
                return resultDelete;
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
                var obtenerInfoLibro = _repositorioProducto.ObtenerProductoPorId(id);
                return obtenerInfoLibro;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.ToString());
            }
        }

        public List<Producto> ObtenerProductos()
        {
            try
            {
                var productos = _repositorioProducto.ObtenerProductos();
                return productos;
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        public bool RegistrarProducto(Producto producto)
        {
            try
            {
                var registroProducto = _repositorioProducto.RegistrarProducto(producto);
                return registroProducto;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.ToString());
            }
        }
    }
}
