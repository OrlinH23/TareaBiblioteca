public class Estante
{
    
    public int NumeroEstante { get; set; }
    public int CapacidadMaxima { get; set; }

    public List<Libro> LibrosenEstante { get; set; } = new List<Libro>();

    public void mostrarLibros()
    {
       Console.WriteLine($"\n--- Contenido del Estante #{NumeroEstante} ---");
        Console.WriteLine($"Capacidad: {CapacidadMaxima} libros.");
        foreach (var libro in LibrosenEstante)
        {
            libro.MostrarInformacion();
        }
    }
}
// La clase Estante representa un estante en la biblioteca, con un número de estante, una capacidad máxima y una lista de libros que contiene. El método mostrarLibros muestra la información de los libros en el estante.

