using Dominio.Entidades.Entidades;

namespace Aplicacion.Administracion.Contratos
{
    public interface IServicioAplicacionDetalleProducto
    {
        public List<DescripcionProducto> ObtenerDetalleProductos();

        public bool EliminarDetalleProducto(int id);

        bool RegistraDetalleProducto(DescripcionProducto producto);
    }
}
