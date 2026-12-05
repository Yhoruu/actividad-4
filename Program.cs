using LaEconomica.Models;

var builder = WebApplication.CreateBuilder(args);

// Servicios MVC (controladores + vistas Razor)
builder.Services.AddControllersWithViews();

var app = builder.Build();

// =====================================================================
// 1) MIDDLEWARE DE MONITOREO (PERFORMANCE)
// ---------------------------------------------------------------------
// SRP (Principio de Responsabilidad Unica): este componente SOLO mide
// tiempos; no sabe nada de productos, vistas ni base de datos.
//
// ODS 9 (Industria, Innovacion e Infraestructura): medir cada peticion
// permite detectar paginas lentas ANTES de que los clientes de Dona
// Martha lo noten, y decidir con datos donde optimizar (consultas, cache,
// hosting). Eficiencia medible = infraestructura que escala.
//
// Va PRIMERO en el pipeline para medir todo lo que ocurre despues
// (archivos estaticos, enrutamiento, controladores, vistas).
// =====================================================================
app.Use(async (context, next) =>
{
    var timer = System.Diagnostics.Stopwatch.StartNew();

    // Encabezado de rastreo: se completa justo antes de enviar la respuesta
    context.Response.OnStarting(() =>
    {
        context.Response.Headers["X-Server-Performance"] = $"{timer.ElapsedMilliseconds}ms";
        return Task.CompletedTask;
    });

    await next(); // Pasamos la peticion al siguiente componente del pipeline

    timer.Stop();
    var elapsedMs = timer.ElapsedMilliseconds;

    // Log de rendimiento en consola
    Console.WriteLine($"[MONITOR] {context.Request.Method} {context.Request.Path} - {elapsedMs}ms");
});

// =====================================================================
// 2) MIDDLEWARE DE MAPA DE SITIO (SITEMAP.XML DINAMICO)
// ---------------------------------------------------------------------
// ODS 9 / visibilidad del negocio: Google y Bing leen /sitemap.xml para
// descubrir que paginas existen. Si Dona Martha agrega un producto, el
// sitemap lo incluye solo, sin editar ningun archivo (no hay archivo
// fisico: se genera "al vuelo"). Mas paginas indexadas = mas clientes
// encontrando la tienda en buscadores.
// =====================================================================
app.Map("/sitemap.xml", appBuilder =>
{
    appBuilder.Run(async context =>
    {
        context.Response.ContentType = "application/xml; charset=utf-8";

        // URL base tomada de la peticion: funciona en localhost y en produccion
        var baseUrl = $"{context.Request.Scheme}://{context.Request.Host}";

        // En un proyecto real aqui se consultaria el ApplicationDbContext con LINQ:
        //   var productos = await db.Productos.Select(p => p.Id).ToListAsync();
        // En este laboratorio usamos el catalogo en memoria (CatalogoProductos).
        var urlsProductos = CatalogoProductos.Todos
            .Select(p => $"  <url><loc>{baseUrl}/productos/detalle/{p.Id}</loc><priority>0.7</priority></url>");

        var sitemapContent =
$@"<?xml version=""1.0"" encoding=""UTF-8""?>
<urlset xmlns=""http://www.sitemaps.org/schemas/sitemap/0.9"">
  <url><loc>{baseUrl}/</loc><priority>1.0</priority></url>
  <url><loc>{baseUrl}/Productos</loc><priority>0.8</priority></url>
  <url><loc>{baseUrl}/promociones-del-mes/barrio-norte</loc><priority>0.9</priority></url>
{string.Join(Environment.NewLine, urlsProductos)}
</urlset>";

        await context.Response.WriteAsync(sitemapContent);
    });
});

// Pipeline estandar de una app MVC (el monitoreo y el sitemap van antes)
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

// Ruta convencional (las acciones con [Route] la ignoran y usan su URL amigable)
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
