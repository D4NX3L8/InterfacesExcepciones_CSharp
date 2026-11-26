namespace RetoExcepciones;

/// <summary>
/// Excepción personalizada para edades fuera del rango permitido (0 - 120 años).
/// </summary>
public class EdadInvalidaException : Exception
{
    public EdadInvalidaException()
        : base("La edad debe estar entre 0 y 120 años")
    {
    }

    public EdadInvalidaException(string message)
        : base(message)
    {
    }
}
