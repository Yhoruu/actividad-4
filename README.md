# La Económica - Actividad 4: Middleware y Rutas Avanzadas

Proyecto ASP.NET Core MVC (.NET 8) con:

1. **Middleware de monitoreo**: registra en consola `[MONITOR] METODO /ruta - Xms` por cada petición.
2. **Middleware de sitemap**: `/sitemap.xml` generado dinámicamente (sin archivo físico).
3. **Ruta SEO por atributos**: `/promociones-del-mes/barrio-norte`.

## Cómo ejecutarlo y tomar las capturas

```bash
dotnet run
```

La app queda en http://localhost:5080. Con la consola visible, abre en el navegador:

| Captura | URL |
|---|---|
| Consola con tiempos (ms) | navega por `/`, `/Productos`, `/productos/detalle/2` y mira la terminal |
| Sitemap XML | http://localhost:5080/sitemap.xml |
| Ruta SEO | http://localhost:5080/promociones-del-mes/barrio-norte |

## Commit requerido

```bash
git add .
git commit -m "feat: implementacion de middleware de monitoreo y rutas seo"
git push
```

> Si ya tienes tu proyecto de "La Económica" con base de datos, copia solo los bloques de
> `Program.cs` (monitoreo + sitemap) y la acción `OfertasEspeciales` de `ProductosController.cs`.
