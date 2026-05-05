public class Persona
{
    public required string Nombre { get; set; }
    public required string Apellido { get; set; }
    public int Edad { get; set; }

  public void saludar()
    {
        Console.WriteLine($"Hola, mi nombre es {Nombre} {Apellido} y tengo {Edad} años.");
    }

}

