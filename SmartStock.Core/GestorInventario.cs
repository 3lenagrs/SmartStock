using System.Diagnostics;

namespace SmartStock.Core;

/// <summary>
/// Gestiona el inventario principal y el escaparate de la tienda
/// </summary>
public class GestorInventario
{
    private const int CapacidadEscaparate = 5;
    private readonly List<Producto> _productos = new();
    private readonly Producto?[] _escaparateDestacado = new Producto?[CapacidadEscaparate];

    /// <summary>
    /// Se dispara cuando una venta deja el stock de un producto por debajo de su minimo
    /// </summary>
    public event EventHandler<StockBajoEventArgs>? StockBajoDetectado;

    /// <summary>
    /// Agrega un producto nuevo al inventario.
    /// </summary>
    /// <param name="producto">Producto que se desea agregar</param>
    public void AgregarProducto(Producto producto)
    {
        ArgumentNullException.ThrowIfNull(producto);

        if (BuscarProducto(producto.Id) is not null)
        {
            throw new InvalidOperationException("Ya existe un producto con ese ID.");
        }

        _productos.Add(producto);
    }

    /// <summary>
    /// Elimina un producto del inventario y del escaparate si estaba destacado
    /// </summary>
    /// <param name="id">Identificador del producto</param>
    /// <returns>True si se elimino; false si no existia</returns>
    public bool EliminarProducto(string id)
    {
        int indice = BuscarIndiceProducto(id);
        if (indice == -1)
        {
            return false;
        }

        Producto productoEliminado = _productos[indice];
        _productos.RemoveAt(indice);
        QuitarDelEscaparate(productoEliminado.Id);

        return true;
    }

    /// <summary>
    /// Busca un producto por su identificador
    /// </summary>
    /// <param name="id">Identificador del producto</param>
    /// <returns>Producto encontrado o null si no existe</returns>
    public Producto? BuscarProducto(string id)
    {
        if (!Utilidades.ValidarFormatoId(id))
        {
            throw new ArgumentException("El ID introducido no tiene un formato valido.");
        }

        string idNormalizado = id.Trim().ToUpperInvariant();
        return _productos.FirstOrDefault(producto => producto.Id == idNormalizado);
    }

    /// <summary>
    /// Modifica nombre, precio y stock minimo de un producto existente.
    /// </summary>
    /// <param name="id">Identificador del producto</param>
    /// <param name="nombre">Nuevo nombre</param>
    /// <param name="precio">Nuevo precio</param>
    /// <param name="stockMinimo">Nuevo stock minimo</param>
    public void ModificarProducto(string id, string nombre, decimal precio, int stockMinimo)
    {
        Producto producto = ObtenerProductoObligatorio(id);
        producto.Nombre = nombre;
        producto.Precio = precio;
        producto.StockMinimo = stockMinimo;
    }

    /// <summary>
    /// Actualiza directamente el stock actual de un producto
    /// </summary>
    /// <param name="id">Identificador del producto</param>
    /// <param name="stockActual">Nuevo stock actual</param>
    public void ActualizarStock(string id, int stockActual)
    {
        Producto producto = ObtenerProductoObligatorio(id);
        producto.Stock = stockActual;
    }

    /// <summary>
    /// Realiza una venta y lanza un evento si el stock resultante es bajo
    /// </summary>
    /// <param name="id">Identificador del producto vendido</param>
    /// <param name="cantidad">Cantidad vendida</param>
    public void VenderProducto(string id, int cantidad)
    {
        Producto producto = ObtenerProductoObligatorio(id);
        VenderProducto(producto, cantidad);
    }

    /// <summary>
    /// Asigna un producto existente a una posicion del escaparate destacado
    /// </summary>
    /// <param name="id">Identificador del producto</param>
    /// <param name="posicion">Posicion del array, entre 0 y 4</param>
    public void AsignarProductoAEscaparate(string id, int posicion)
    {
        if (posicion < 0 || posicion >= _escaparateDestacado.Length)
        {
            throw new ArgumentOutOfRangeException(nameof(posicion), "La posicion del escaparate debe estar entre 0 y 4.");
        }

        Producto producto = ObtenerProductoObligatorio(id);
        _escaparateDestacado[posicion] = producto;
    }

    /// <summary>
    /// Devuelve una copia de los productos actuales
    /// </summary>
    /// <returns>Lista de productos del inventario</returns>
    public IReadOnlyList<Producto> ObtenerInventario()
    {
        return _productos.AsReadOnly();
    }

    /// <summary>
    /// Devuelve una copia del escaparate destacado
    /// </summary>
    /// <returns>Array con los productos destacados o null en huecos vacios</returns>
    public Producto?[] ObtenerEscaparate()
    {
        return (Producto?[])_escaparateDestacado.Clone();
    }

    private void VenderProducto(Producto producto, int cantidad)
    {
        Debug.Assert(producto is not null, "El producto no deberia llegar nulo al proceso de venta.");

        if (cantidad <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(cantidad), "La cantidad vendida debe ser mayor que cero.");
        }

        if (cantidad > producto.Stock)
        {
            throw new InvalidOperationException("No se puede vender mas stock del disponible.");
        }

        producto.Stock -= cantidad;

        if (producto.Stock < producto.StockMinimo)
        {
            // Disparo del evento: la consola se suscribe y muestra la alerta sin comprobar manualmente el stock
            OnStockBajoDetectado(new StockBajoEventArgs(producto, cantidad));
        }
    }

    private Producto ObtenerProductoObligatorio(string id)
    {
        Producto? producto = BuscarProducto(id);
        if (producto is null)
        {
            throw new KeyNotFoundException("No se encontro ningun producto con ese ID.");
        }

        return producto;
    }

    private int BuscarIndiceProducto(string id)
    {
        Debug.Assert(id is not null, "El ID nunca deberia llegar nulo a la busqueda interna.");

        if (!Utilidades.ValidarFormatoId(id))
        {
            throw new ArgumentException("El ID introducido no tiene un formato valido.");
        }

        string idNormalizado = id.Trim().ToUpperInvariant();
        return _productos.FindIndex(producto => producto.Id == idNormalizado);
    }

    private void QuitarDelEscaparate(string id)
    {
        Debug.Assert(Utilidades.ValidarFormatoId(id), "El ID que llega al escaparate debe ser valido.");

        for (int i = 0; i < _escaparateDestacado.Length; i++)
        {
            if (_escaparateDestacado[i]?.Id == id)
            {
                _escaparateDestacado[i] = null;
            }
        }
    }

    private void OnStockBajoDetectado(StockBajoEventArgs e)
    {
        StockBajoDetectado?.Invoke(this, e);
    }
}
