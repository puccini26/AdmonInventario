namespace Dominio.Entidades.Entidades
{
    public  class DescripcionProducto
    {
        public int Id { get; set; }
        public string NombreProducto { get; set; }
        public string Descripcion { get; set; }
        public DateTime FechaCreacion { get; set; }
        public DateTime FechaVencimiento { get; set; }
        public int ProductoId { get; set; }
        public string TipoProducto { get; set; }

        public string FechaS { get; set; }

    }
}
