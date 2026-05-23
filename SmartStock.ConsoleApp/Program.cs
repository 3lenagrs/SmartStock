using System.Globalization;
using SmartStock.Core;

CultureInfo.DefaultThreadCurrentCulture = new CultureInfo("es-ES");
CultureInfo.DefaultThreadCurrentUICulture = new CultureInfo("es-ES");

GestorInventario gestor = new();
gestor.StockBajoDetectado += MostrarAlertaStockBajo;

bool continuar = true;

do
{
    MostrarMenu();

    try
    {
        int opcion = LeerEntero("Elige una opcion: ");
        Console.WriteLine();

        switch (opcion)
        {
            case 1:
                AltaProducto(gestor);
                break;
            case 2:
                BajaProducto(gestor);
                break;
            case 3:
                ModificarProducto(gestor);
                break;
            case 4:
                ActualizarStock(gestor);
                break;
            case 5:
                VenderProducto(gestor);
                break;
            case 6:
                VerInventario(gestor);
                break;
            case 7:
                GestionEscaparate(gestor);
                break;
            case 8:
                continuar = false;
                Console.WriteLine("Saliendo de SmartStock...");
                break;
            default:
                Console.WriteLine("Opcion no valida. Intentalo de nuevo.");
                break;
        }
    }
    catch (Exception ex)
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine($"Error: {ex.Message}");
        Console.ResetColor();
    }

    if (continuar)
    {
        Pausar();
    }
}
while (continuar);

static void MostrarMenu()
{
    Console.Clear();
    Console.WriteLine("==========================================");
    Console.WriteLine("        SmartStock - Gestion Reactiva      ");
    Console.WriteLine("==========================================");
    Console.WriteLine("1. Alta de Producto");
    Console.WriteLine("2. Baja de Producto");
    Console.WriteLine("3. Modificacion de Producto");
    Console.WriteLine("4. Actualizar stock de Productos");
    Console.WriteLine("5. Venta de Producto");
    Console.WriteLine("6. Ver Inventario");
    Console.WriteLine("7. Gestion de Escaparate");
    Console.WriteLine("8. Salir");
    Console.WriteLine("==========================================");
}

static void AltaProducto(GestorInventario gestor)
{
    try
    {
        Console.WriteLine("ALTA DE PRODUCTO");
        string id = LeerTexto("ID: ");
        string nombre = LeerTexto("Nombre: ");
        decimal precio = LeerDecimal("Precio: ");
        int stock = LeerEntero("Stock inicial: ");
        int stockMinimo = LeerEntero("Stock minimo: ");
        CategoriaProducto categoria = LeerCategoria();

        Producto producto = new(id, nombre, precio, stock, stockMinimo, categoria);
        gestor.AgregarProducto(producto);

        Console.WriteLine("Producto agregado correctamente.");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"No se pudo dar de alta el producto: {ex.Message}");
    }
}

static void BajaProducto(GestorInventario gestor)
{
    try
    {
        Console.WriteLine("BAJA DE PRODUCTO");
        string id = LeerTexto("ID del producto: ");
        Producto? producto = gestor.BuscarProducto(id);

        if (producto is null)
        {
            Console.WriteLine("No existe ningun producto con ese ID");
            return;
        }

        Console.WriteLine(producto);
        string confirmacion = LeerTexto("Confirma la baja? (Si/No): ");

        if (confirmacion.Equals("Si", StringComparison.OrdinalIgnoreCase))
        {
            gestor.EliminarProducto(id);
            Console.WriteLine("Producto eliminado correctamente.");
        }
        else
        {
            Console.WriteLine("Baja cancelada.");
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"No se pudo eliminar el producto: {ex.Message}");
    }
}

static void ModificarProducto(GestorInventario gestor)
{
    try
    {
        Console.WriteLine("MODIFICACION DE PRODUCTO");
        string id = LeerTexto("ID del producto: ");
        Producto? producto = gestor.BuscarProducto(id);

        if (producto is null)
        {
            Console.WriteLine("No existe ningun producto con ese ID");
            return;
        }

        Console.WriteLine("Producto actual:");
        Console.WriteLine(producto);

        string nombre = LeerTexto("Nuevo nombre: ");
        decimal precio = LeerDecimal("Nuevo precio: ");
        int stockMinimo = LeerEntero("Nuevo stock minimo: ");

        gestor.ModificarProducto(id, nombre, precio, stockMinimo);
        Console.WriteLine("Producto modificado correctamente.");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"No se pudo modificar el producto: {ex.Message}");
    }
}

static void ActualizarStock(GestorInventario gestor)
{
    try
    {
        Console.WriteLine("ACTUALIZAR STOCK");
        string id = LeerTexto("ID del producto: ");
        int stockActual = LeerEntero("Nuevo stock actual: ");

        gestor.ActualizarStock(id, stockActual);
        Console.WriteLine("Stock actualizado correctamente");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"No se pudo actualizar el stock: {ex.Message}");
    }
}

static void VenderProducto(GestorInventario gestor)
{
    try
    {
        Console.WriteLine("VENTA DE PRODUCTO");
        string id = LeerTexto("ID del producto: ");
        int cantidad = LeerEntero("Cantidad vendida: ");

        gestor.VenderProducto(id, cantidad);
        Console.WriteLine("Venta realizada correctamente");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"No se pudo realizar la venta: {ex.Message}");
    }
}

static void VerInventario(GestorInventario gestor)
{
    Console.WriteLine("INVENTARIO");
    IReadOnlyList<Producto> productos = gestor.ObtenerInventario();

    if (productos.Count == 0)
    {
        Console.WriteLine("El inventario esta vacio");
        return;
    }

    foreach (Producto producto in productos)
    {
        Console.WriteLine(producto);
    }
}

static void GestionEscaparate(GestorInventario gestor)
{
    try
    {
        Console.WriteLine("GESTION DE ESCAPARATE");
        MostrarEscaparate(gestor);

        string id = LeerTexto("ID del producto a destacar: ");
        int posicion = LeerEntero("Posicion del escaparate (0-4): ");

        gestor.AsignarProductoAEscaparate(id, posicion);
        Console.WriteLine("Producto asignado al escaparate correctamente");

        MostrarEscaparate(gestor);
    }
    catch (Exception ex)
    {
        Console.WriteLine($"No se pudo gestionar el escaparate: {ex.Message}");
    }
}

static void MostrarEscaparate(GestorInventario gestor)
{
    Producto?[] escaparate = gestor.ObtenerEscaparate();

    Console.WriteLine("Escaparate destacado:");
    for (int i = 0; i < escaparate.Length; i++)
    {
        string texto = escaparate[i] is null ? "Hueco libre" : escaparate[i]!.ToString();
        Console.WriteLine($"[{i}] {texto}");
    }
}

static CategoriaProducto LeerCategoria()
{
    while (true)
    {
        try
        {
            Console.WriteLine("Categoria:");
            foreach (CategoriaProducto categoria in Enum.GetValues<CategoriaProducto>())
            {
                Console.WriteLine($"{(int)categoria}. {categoria}");
            }

            int valor = LeerEntero("Elige categoria: ");
            if (Enum.IsDefined(typeof(CategoriaProducto), valor))
            {
                return (CategoriaProducto)valor;
            }

            Console.WriteLine("Categoria no valida.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error leyendo la categoria: {ex.Message}");
        }
    }
}

static string LeerTexto(string mensaje)
{
    while (true)
    {
        try
        {
            Console.Write(mensaje);
            string? entrada = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(entrada))
            {
                throw new FormatException("El texto no puede estar vacio");
            }

            return entrada.Trim();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Entrada no valida: {ex.Message}");
        }
    }
}

static int LeerEntero(string mensaje)
{
    while (true)
    {
        try
        {
            Console.Write(mensaje);
            string? entrada = Console.ReadLine();
            return int.Parse(entrada ?? string.Empty);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Numero entero no valido: {ex.Message}");
        }
    }
}

static decimal LeerDecimal(string mensaje)
{
    while (true)
    {
        try
        {
            Console.Write(mensaje);
            string? entrada = Console.ReadLine();
            return decimal.Parse(entrada ?? string.Empty);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Numero decimal no valido: {ex.Message}");
        }
    }
}

static void MostrarAlertaStockBajo(object? sender, StockBajoEventArgs e)
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine();
    Console.WriteLine("ALERTA AUTOMATICA: STOCK BAJO DETECTADO");
    Console.WriteLine($"Producto: {e.Producto.Nombre} ({e.Producto.Id})");
    Console.WriteLine($"Cantidad vendida: {e.CantidadVendida}");
    Console.WriteLine($"Stock actual: {e.Producto.Stock}");
    Console.WriteLine($"Stock minimo: {e.Producto.StockMinimo}");
    Console.ResetColor();
    Console.WriteLine();
}

static void Pausar()
{
    Console.WriteLine();
    Console.Write("Pulsa ENTER para continuar...");
    Console.ReadLine();
}
