using Dominio.Entidades.Entidades;

namespace Dominio.Administracion.Repositorio
{
    public interface IRepositorioDetalleProducto
    {
        public List<DescripcionProducto> ObtenerDetalleProductos();

        public bool EliminarDetalleProducto(int id);

        bool RegistraDetalleProducto(DescripcionProducto producto);
    }
}
