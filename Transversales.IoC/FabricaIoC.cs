using Aplicacion.Administracion.Contratos;
using Aplicacion.Administracion.Implementacion;
using Datos.Administracion.Repositorio;
using Dominio.Administracion.Repositorio;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Unity;

namespace Transversales.IoC
{
    public static class FabricaIoC
    {
        public static readonly IUnityContainer Contenedor;

        static FabricaIoC()
        {
            Contenedor = new UnityContainer();

            //REGISTRO DE SERVICIOS DE APLICACION
            Contenedor.RegisterType<IServicioAplicacionProducto, ServicioAplicacionProducto>();
            Contenedor.RegisterType<IServicioAplicacionDetalleProducto, ServicioAplicacionDetalleProducto>();


            //REGISTRO DE REPOSITORIOS
            Contenedor.RegisterType<IRepositorioProducto, RepositorioProducto>();
            Contenedor.RegisterType<IRepositorioDetalleProducto, RepositorioDetalleProducto>();
        }

        public static TServicio Resolver<TServicio>()
        {
            return Contenedor.Resolve<TServicio>();
        }
    }
}
