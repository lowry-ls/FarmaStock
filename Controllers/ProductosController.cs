
using Microsoft.AspNetCore.Mvc;

namespace Actividad04Middleware.Controllers
{
    public class ProductosController : Controller
    {
        // RUTA PERSONALIZADA SEO-FRIENDLY
        // Permite acceder a las promociones mediante una URL amigable.

        [Route("promociones-del-mes/barrio-norte")]
        public IActionResult OfertasEspeciales()
        {
            ViewData["Message"] = "Ofertas exclusivas para los vecinos del barrio.";

            return View();
        }
    }
}
