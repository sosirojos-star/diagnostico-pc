// Diagnóstico PC — Proyecto de portafolio
// Muestra información básica del equipo (sistema operativo, procesador,
// memoria RAM y discos) y genera un reporte sencillo de diagnóstico en .txt.
// Autor: Luis Mario Medina Bucio (sosirojos-star)
// Lenguaje: C# (.NET 8). Sin dependencias externas.

using System.Runtime.InteropServices;

Console.OutputEncoding = System.Text.Encoding.UTF8;

while (true)
{
    Console.Clear();
    Console.WriteLine("========================================");
    Console.WriteLine("   DIAGNÓSTICO DE PC - Versión 1.0");
    Console.WriteLine("========================================");
    Console.WriteLine("1. Ver información del equipo");
    Console.WriteLine("2. Generar reporte de diagnóstico (.txt)");
    Console.WriteLine("3. Salir");
    Console.WriteLine("----------------------------------------");
    Console.Write("Elige una opción: ");

    string? opcion = Console.ReadLine();

    switch (opcion)
    {
        case "1":
            MostrarInformacion();
            break;
        case "2":
            GenerarReporte();
            break;
        case "3":
            Console.WriteLine("Saliendo... ¡Gracias!");
            return;
        default:
            Console.WriteLine("Opción no válida. Presiona Enter para continuar.");
            Console.ReadLine();
            break;
    }
}

static void MostrarInformacion()
{
    Console.Clear();
    Console.WriteLine("===== INFORMACIÓN DEL EQUIPO =====");
    Console.WriteLine(ObtenerResumen());
    Console.WriteLine();
    Console.WriteLine("Presiona Enter para volver al menú...");
    Console.ReadLine();
}

static void GenerarReporte()
{
    string nombreArchivo = $"diagnostico-{DateTime.Now:yyyyMMdd-HHmmss}.txt";
    string contenido = "REPORTE DE DIAGNÓSTICO DE PC" + Environment.NewLine
        + "Generado: " + DateTime.Now.ToString("dd/MM/yyyy HH:mm") + Environment.NewLine
        + "Equipo revisado por: Luis Mario Medina Bucio" + Environment.NewLine
        + new string('=', 45) + Environment.NewLine
        + ObtenerResumen() + Environment.NewLine;

    File.WriteAllText(nombreArchivo, contenido);
    Console.WriteLine();
    Console.WriteLine($"Reporte guardado como: {nombreArchivo}");
    Console.WriteLine("Presiona Enter para volver al menú...");
    Console.ReadLine();
}

static string ObtenerResumen()
{
    var lineas = new List<string>
    {
        $"Fecha y hora: {DateTime.Now:dd/MM/yyyy HH:mm}",
        "",
        "--- Sistema operativo ---",
        $"Sistema: {RuntimeInformation.OSDescription}",
        $"Arquitectura: {RuntimeInformation.OSArchitecture}",
        $"Framework: {RuntimeInformation.FrameworkDescription}",
        "",
        "--- Procesador ---",
        $"Procesador: {ObtenerNombreProcesador()}",
        $"Núcleos lógicos: {Environment.ProcessorCount}",
        "",
        "--- Memoria RAM ---",
        $"Memoria total disponible: {BytesAGigabytes(GC.GetGCMemoryInfo().TotalAvailableMemoryBytes):F2} GB",
        "",
        "--- Discos ---"
    };

    foreach (var disco in DriveInfo.GetDrives())
    {
        if (!disco.IsReady || disco.TotalSize == 0)
        {
            continue;
        }

        double totalGb = BytesAGigabytes(disco.TotalSize);
        double libreGb = BytesAGigabytes(disco.AvailableFreeSpace);
        double porcentajeLibre = totalGb > 0 ? libreGb / totalGb * 100 : 0;
        string estado = porcentajeLibre < 10 ? "¡Poco espacio libre!" : "OK";
        lineas.Add($"{disco.Name} ({disco.DriveType}) - Total: {totalGb:F2} GB, Libre: {libreGb:F2} GB ({porcentajeLibre:F1}%) - {estado}");
    }

    return string.Join(Environment.NewLine, lineas);
}

static string ObtenerNombreProcesador()
{
    string? nombre = Environment.GetEnvironmentVariable("PROCESSOR_IDENTIFIER");
    if (!string.IsNullOrWhiteSpace(nombre))
    {
        return nombre.Trim();
    }

    return "No disponible en este sistema";
}

static double BytesAGigabytes(long bytes) => bytes / 1024.0 / 1024.0 / 1024.0;
