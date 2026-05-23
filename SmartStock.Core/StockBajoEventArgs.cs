namespace SmartStock.Core;

/// <summary>
/// Datos del evento que se lanza cuando un producto queda por debajo de su stock minimo.
/// </summary>
public class StockBajoEventArgs : EventArgs
{
    /// <summary>
    /// Inicializa una nueva instancia de la clase <see cref="StockBajoEventArgs"/>.
    /// </summary>
    /// <param name="producto">Producto afectado por el stock bajo.</param>
    /// <param name="cantidadVendida">Cantidad vendida en la operacion.</param>
    public StockBajoEventArgs(Producto producto, int cantidadVendida)
    {
        Producto = producto;
        CantidadVendida = cantidadVendida;
    }

    /// <summary>
    /// Producto que ha quedado por debajo del stock minimo.
    /// </summary>
    public Producto Producto { get; }

    /// <summary>
    /// Cantidad vendida en la operacion que provoco la alerta.
    /// </summary>
    public int CantidadVendida { get; }
}
