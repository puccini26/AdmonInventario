using Aplicacion.Administracion.Contratos;
using Dominio.Entidades.Entidades;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Transversales.IoC;

namespace WebApi.Controllers
{
    [ApiController]
    [AllowAnonymous]
    [Route("[controller]")]
    public class ProductoController : ControllerBase
    {
        private IServicioAplicacionProducto _servicioAplicacionProducto;
        private IServicioAplicacionProducto servicioAplicacionProducto
        {
            get { return _servicioAplicacionProducto ?? (_servicioAplicacionProducto = FabricaIoC.Resolver<IServicioAplicacionProducto>()); }
        }

        private readonly ILogger<ProductoController> _logger;

        public ProductoController(ILogger<ProductoController> logger)
        {
            _logger = logger;
        }

        [AllowAnonymous]
        [HttpGet(Name = "GetProductos")]
        public ActionResult GetProductos()
        {
            try
            {
                var listadoLibros = servicioAplicacionProducto.ObtenerProductos();
                var serializedObject = JsonConvert.SerializeObject(listadoLibros);
                return Ok(serializedObject);
            }
            catch (Exception ex)
            {
                throw;
            }
        }
    }
}
