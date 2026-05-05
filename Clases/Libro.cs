public class Libro
{
    public required string  Titulo { get; set; }
    public required string  Autor { get; set; }

    public int AnioPublicacion { get; set; }

public void MostrarInformacion()
    {
Console.WriteLine($"Libro: {Titulo} | Autor: {Autor} | Año: {AnioPublicacion}");

    }
}

// La clase Libro representa un libro con un título, 
// autor y año de publicación. El método MostrarInformacion muestra la información del libro en la consola.