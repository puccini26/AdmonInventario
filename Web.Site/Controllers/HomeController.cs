using Aplicacion.Administracion.Contratos;
using Datos.Administracion.UnidadDeTrabajo;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Diagnostics;
using Transversales.IoC;
using Web.Site.Models;

namespace Web.Site.Controllers
{
    public class HomeController : Controller
    {
        //private IServicioAplicacionLibreria _servicioAplicacionLibreria;
        //private IServicioAplicacionLibreria servicioAplicacionLibreria
        //{
        //    get { return _servicioAplicacionLibreria ?? (_servicioAplicacionLibreria = FabricaIoC.Resolver<IServicioAplicacionLibreria>()); }
        //}

        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            return View();
        }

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