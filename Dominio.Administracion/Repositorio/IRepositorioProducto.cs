using Dominio.Entidades.Entidades;

namespace Dominio.Administracion.Repositorio
{
    public interface IRepositorioProducto
    {
        bool RegistrarProducto(Producto producto);
        public List<Producto> ObtenerProductos();

        public bool EliminarProducto(int id);
        Producto ObtenerProductoPorId(int id);
        bool EditarProducto(Producto producto);
    }
}
