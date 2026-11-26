using System.Text;
using RetoExcepciones;

Console.OutputEncoding = Encoding.UTF8;

Console.WriteLine("=== Reto excepciones: validación de edad ===");
Console.Write("Ingrese su edad: ");
string entrada = Console.ReadLine() ?? string.Empty;

try
{
    // int.Parse lanza FormatException cuando la entrada no es un número entero.
    int edad = int.Parse(entrada);

    // Fuera de rango: se lanza la excepción personalizada del reto.
    if (edad < 0 || edad > 120)
    {
        throw new EdadInvalidaException("La edad debe estar entre 0 y 120 años");
    }

    Console.WriteLine($"Edad válida: {edad} años");
}
catch (FormatException)
{
    Console.WriteLine("Error: Debes introducir un número válido");
}
catch (OverflowException)
{
    Console.WriteLine("Error: Debes introducir un número válido");
}
catch (EdadInvalidaException ex)
{
    Console.WriteLine(ex.Message);
}
finally
{
    Console.WriteLine("Proceso de validación finalizado");
}
