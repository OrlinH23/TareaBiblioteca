




Libro libro1 = new Libro { Titulo = "El Principito", Autor = "Antoine de Saint-Exupéry", AnioPublicacion = 1943 };
Libro libro2 = new Libro { Titulo = "Cien años de soledad", Autor = "Gabriel García Márquez", AnioPublicacion = 1967 };
Libro libro3 = new Libro { Titulo = "El Código Da Vinci", Autor = "Dan Brown", AnioPublicacion = 2003 };

Persona persona1 = new Persona { Nombre = "Sofía", Apellido = "García", Edad = 25 };
 Persona persona2 = new Persona { Nombre = "Orlin", Apellido = "Hernandez", Edad = 35 };

 Estante miEstante = new Estante { NumeroEstante = 1, CapacidadMaxima = 5 };

miEstante.LibrosenEstante.Add(libro1);
miEstante.LibrosenEstante.Add(libro2);
miEstante.LibrosenEstante.Add(libro3);

Console.WriteLine("=== INFORMACIÓN DE PERSONAS ===");
 persona1.saludar();
 persona2.saludar();

 Console.WriteLine("\n=== INFORMACIÓN DE LIBROS ===");
        libro1.MostrarInformacion();
        libro2.MostrarInformacion();
        libro3.MostrarInformacion();

miEstante.mostrarLibros();

