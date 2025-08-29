using Aplicacion.Administracion.Contratos;
using Aplicacion.Administracion.Implementacion;
using Datos.Administracion.UnidadDeTrabajo;
using Dominio.Entidades.Entidades;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System;
using System.Diagnostics;
using System.Web;
using Transversales.IoC;
using Web.Site.Models;

namespace Web.Site.Controllers
{
    public class DetalleProductoController : Controller
    {
        private IServicioAplicacionProducto _servicioAplicacionProducto;
        private IServicioAplicacionDetalleProducto _servicioAplicacionDetalleProducto;

        #region Instancias del contrato de la capa de aplicacion

        private IServicioAplicacionProducto servicioAplicacionProducto
        {
            get { return _servicioAplicacionProducto ?? (_servicioAplicacionProducto = FabricaIoC.Resolver<IServicioAplicacionProducto>()); }
        }

        private IServicioAplicacionDetalleProducto servicioAplicacionDetalleProducto
        {
            get { return _servicioAplicacionDetalleProducto ?? (_servicioAplicacionDetalleProducto = FabricaIoC.Resolver<IServicioAplicacionDetalleProducto>()); }
        }

        #endregion

        private readonly ILogger<DetalleProductoController> _logger;

        public DetalleProductoController(ILogger<DetalleProductoController> logger)
        {
            _logger = logger;
        }
        public IActionResult Add()
        {
            return View();
        }


        [HttpPost]
        public ActionResult RegistrarDetalleProducto(DescripcionProducto producto)
        {
            try
            {
                var resultRegistro = servicioAplicacionDetalleProducto.RegistraDetalleProducto(producto);
                return Json(resultRegistro);
            }
            catch (Exception ex)
            {
                return Json("Error");
            }
        }
    }
}