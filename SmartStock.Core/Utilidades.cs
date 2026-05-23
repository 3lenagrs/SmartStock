namespace SmartStock.Core;

/// <summary>
/// Contiene funciones auxiliares reutilizables para SmartStock.
/// </summary>
public static class Utilidades
{
    private const decimal TipoIva = 0.21m;

    /// <summary>
    /// Calcula el impuesto aplicado a un precio.
    /// </summary>
    /// <param name="precio">Precio base del producto.</param>
    /// <returns>Importe del impuesto.</returns>
    public static decimal CalcularImpuesto(decimal precio)
    {
        if (precio < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(precio), "El precio no puede ser negativo.");
        }

        return decimal.Round(precio * TipoIva, 2);
    }

    /// <summary>
    /// Valida que un identificador tenga un formato simple y seguro.
    /// </summary>
    /// <param name="id">Identificador a validar.</param>
    /// <returns>True si el identificador es valido; en caso contrario, false.</returns>
    public static bool ValidarFormatoId(string? id)
    {
        if (string.IsNullOrWhiteSpace(id))
        {
            return false;
        }

        foreach (char caracter in id.Trim())
        {
            if (!char.IsLetterOrDigit(caracter) && caracter != '-' && caracter != '_')
            {
                return false;
            }
        }

        return true;
    }
}
