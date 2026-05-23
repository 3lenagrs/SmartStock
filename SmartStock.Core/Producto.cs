namespace SmartStock.Core;

/// <summary>
/// Representa un producto de la tienda con precio, stock y categoria
/// </summary>
public class Producto
{
    private string _id = string.Empty;
    private string _nombre = string.Empty;
    private decimal _precio;
    private int _stock;
    private int _stockMinimo;
    private CategoriaProducto _categoria;

    /// <summary>
    /// Inicializa una nueva instancia de la clase <see cref="Producto"/>
    /// </summary>
    /// <param name="id">Identificador unico del producto</param>
    /// <param name="nombre">Nombre visible del producto</param>
    /// <param name="precio">Precio sin impuestos</param>
    /// <param name="stock">Cantidad inicial disponible</param>
    /// <param name="stockMinimo">Cantidad minima antes de lanzar una alerta</param>
    /// <param name="categoria">Categoria del producto</param>
    public Producto(
        string id,
        string nombre,
        decimal precio,
        int stock,
        int stockMinimo,
        CategoriaProducto categoria)
    {
        Id = id;
        Nombre = nombre;
        Precio = precio;
        Stock = stock;
        StockMinimo = stockMinimo;
        Categoria = categoria;
    }

    /// <summary>
    /// Obtiene o establece el identificador unico del producto
    /// </summary>
    public string Id
    {
        get => _id;
        set
        {
            if (!Utilidades.ValidarFormatoId(value))
            {
                throw new ArgumentException("El ID no puede estar vacio y solo puede contener letras, numeros, guiones o guiones bajos.");
            }

            _id = value.Trim().ToUpperInvariant();
        }
    }

    /// <summary>
    /// Obtiene o establece el nombre del producto
    /// </summary>
    public string Nombre
    {
        get => _nombre;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("El nombre del producto no puede estar vacio.");
            }

            _nombre = value.Trim();
        }
    }

    /// <summary>
    /// Obtiene o establece el precio sin impuestos
    /// </summary>
    public decimal Precio
    {
        get => _precio;
        set
        {
            if (value < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(value), "El precio no puede ser negativo.");
            }

            _precio = value;
        }
    }

    /// <summary>
    /// Obtiene o establece el stock disponible
    /// </summary>
    public int Stock
    {
        get => _stock;
        set
        {
            if (value < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(value), "El stock no puede ser negativo.");
            }

            _stock = value;
        }
    }

    /// <summary>
    /// Obtiene o establece el stock minimo permitido antes de avisar
    /// </summary>
    public int StockMinimo
    {
        get => _stockMinimo;
        set
        {
            if (value < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(value), "El stock minimo no puede ser negativo.");
            }

            _stockMinimo = value;
        }
    }

    /// <summary>
    /// Obtiene o establece la categoria del producto
    /// </summary>
    public CategoriaProducto Categoria
    {
        get => _categoria;
        set => _categoria = value;
    }

    /// <summary>
    /// Devuelve una cadena formateada con los datos principales del producto
    /// </summary>
    /// <returns>Texto listo para mostrar en consola</returns>
    public override string ToString()
    {
        decimal iva = Utilidades.CalcularImpuesto(Precio);
        decimal precioFinal = Precio + iva;

        return $"{Id,-10} | {Nombre,-25} | {Categoria,-12} | Precio: {Precio,8:C} | IVA: {iva,8:C} | Total: {precioFinal,8:C} | Stock: {Stock,4} | Minimo: {StockMinimo,4}";
    }
}
