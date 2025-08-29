using Dominio.Entidades.Entidades;

namespace Aplicacion.Administracion.Contratos
{
    public interface IServicioAplicacionProducto
    {
        bool RegistrarProducto(Producto producto);

        public List<Producto> ObtenerProductos();

        public bool EliminarProducto(int id);

        Producto ObtenerProductoPorId(int id);
        bool EditarProducto(Producto producto);
    }
}
