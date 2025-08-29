using Aplicacion.Administracion.Contratos;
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
    public class ProductoController : Controller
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


        private readonly ILogger<ProductoController> _logger;

        public ProductoController(ILogger<ProductoController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Add()
        {
            return View();
        }

        public IActionResult Edit(int Id)
        {
            return View();
        }

        public ActionResult ObtenerDetalleProducto()
        {
            try
            {
                var listadoProductos = servicioAplicacionDetalleProducto.ObtenerDetalleProductos();
                var serializedObject = JsonConvert.SerializeObject(listadoProductos);
                return Ok(serializedObject);
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        [HttpPost]
        public ActionResult EliminarDetalleProducto(int id)
        {
            try
            {
                var resultDelete = servicioAplicacionDetalleProducto.EliminarDetalleProducto(id);

                if (resultDelete)
                    return Json(resultDelete);
                else
                    return Json("Error");

            }
            catch (Exception ex)
            {
                return Json("Error");
            }
        }


        #region TIPOS DE PRODUCTOS

        [HttpGet]
        public ActionResult ObtenerProductos()
        {
            try
            {
                var listadoProductos = servicioAplicacionProducto.ObtenerProductos();
                var serializedObject = JsonConvert.SerializeObject(listadoProductos);
                return Ok(serializedObject);
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        [HttpPost]
        public ActionResult RegistrarProducto(Producto Producto)
        {
            try
            {
                var resultRegistro = servicioAplicacionProducto.RegistrarProducto(Producto);
                return Json(resultRegistro);
            }
            catch (Exception ex)
            {
                return Json("Error");
            }
        }

        [HttpPost]
        public ActionResult EditarProducto(Producto Producto)
        {
            try
            {
                var resultRegistro = servicioAplicacionProducto.EditarProducto(Producto);
                return Json(resultRegistro);
            }
            catch (Exception ex)
            {
                return Json("Error");
            }
        }

        [HttpPost]
        public ActionResult EliminarProducto(int id)
        {
            try
            {
                var resultDelete = servicioAplicacionProducto.EliminarProducto(id);

                if (resultDelete)
                    return Json(resultDelete);
                else
                    return Json("Error");

            }
            catch (Exception ex)
            {
                return Json("Error");
            }
        }

        [HttpGet]
        public ActionResult ObtenerProductoPorId(int id)
        {
            try
            {
                var listadoAutores = servicioAplicacionProducto.ObtenerProductoPorId(id);
                var serializedObject = JsonConvert.SerializeObject(listadoAutores);
                return Ok(serializedObject);
            }
            catch (Exception ex)
            {
                return Json("Error");
            }
        }


        #endregion


        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}