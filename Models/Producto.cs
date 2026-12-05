namespace LaEconomica.Models;

public class Producto
{
    public int Id { get; set; }
    public string Nombre { get; set; } = "";
    public decimal Precio { get; set; }
    public decimal? PrecioOferta { get; set; }   // null = sin descuento
    public bool EnOferta => PrecioOferta.HasValue;
}

// Catalogo en memoria para el laboratorio.
// En el proyecto real esto vive en la base de datos (ApplicationDbContext).
public static class CatalogoProductos
{
    public static readonly List<Producto> Todos = new()
    {
        new Producto { Id = 1, Nombre = "Arroz 1 kg",        Precio = 8.50m },
        new Producto { Id = 2, Nombre = "Aceite 900 ml",     Precio = 15.00m, PrecioOferta = 12.50m },
        new Producto { Id = 3, Nombre = "Azucar 1 kg",       Precio = 7.00m },
        new Producto { Id = 4, Nombre = "Fideo 500 g",       Precio = 6.00m,  PrecioOferta = 4.50m },
        new Producto { Id = 5, Nombre = "Leche 1 litro",     Precio = 9.00m },
        new Producto { Id = 6, Nombre = "Harina 1 kg",       Precio = 8.00m,  PrecioOferta = 6.50m },
    };
}
