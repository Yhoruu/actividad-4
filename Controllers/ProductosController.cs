using LaEconomica.Models;
using Microsoft.AspNetCore.Mvc;

namespace LaEconomica.Controllers;

public class ProductosController : Controller
{
    // Ruta convencional: /Productos
    public IActionResult Index()
    {
        return View(CatalogoProductos.Todos);
    }

    // Ruta por atributo: /productos/detalle/3
    [Route("productos/detalle/{id:int}")]
    public IActionResult Detalle(int id)
    {
        var producto = CatalogoProductos.Todos.FirstOrDefault(p => p.Id == id);
        if (producto == null) return NotFound();
        return View(producto);
    }

    // RUTA PERSONALIZADA (SEO): ignora el patron convencional /Productos/OfertasEspeciales
    // y expone una URL corta, legible y facil de recordar y de compartir.
    //
    // ODS 9 / escalabilidad y visibilidad: las URLs con palabras clave
    // ("promociones-del-mes") son mejor entendidas por buscadores y por los
    // vecinos del barrio; si el nombre de la clase o accion cambia, la URL
    // publica NO cambia, asi los enlaces ya compartidos siguen funcionando.
    [Route("promociones-del-mes/barrio-norte")]
    public IActionResult OfertasEspeciales()
    {
        ViewData["Message"] = "Ofertas exclusivas para los vecinos del barrio.";

        // Filtro LINQ: solo productos con descuento
        var ofertas = CatalogoProductos.Todos.Where(p => p.EnOferta).ToList();
        return View(ofertas);
    }
}
