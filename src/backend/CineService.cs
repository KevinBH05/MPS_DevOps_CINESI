namespace CineSi;

public class CineService
{
    private readonly List<Sesion> _sesiones;

    // Exponemos IReadOnlyList para que nadie pueda hacer .Clear() o .Add() desde fuera por accidente
    public IReadOnlyList<Sesion> Sesiones => _sesiones;

    public CineService()
    {
        ISalaFactory salaGrande = new SalaGrandeFactory();
        ISalaFactory salaPequena = new SalaPequenaFactory();

        var peli1 = new Pelicula(1, "Avengers: Doomsday", 165, "Ciencia Ficción", 12);
        var peli2 = new Pelicula(2, "Pesadilla antes de Navidad", 76, "Fantasía", 3);
        var peli3 = new Pelicula(3, "Klaus", 96, "Comedia", 3);

        var sesion1 = new Sesion(1, DateTime.Today.AddHours(18), salaGrande.CrearSala(), peli1);
        var sesion2 = new Sesion(2, DateTime.Today.AddHours(20).AddMinutes(30), salaPequena.CrearSala(), peli2);
        var sesion3 = new Sesion(3, DateTime.Today.AddHours(22), salaPequena.CrearSala(), peli3);

        // Butaca B3 vendida de ejemplo en la sesión 1
        var b3 = sesion1.Sala.ObtenerAsiento('B', 3);
        sesion1.BloquearAsientos(new[] { b3 }, clienteId: 99);
        var compraPrevia = new Compra(99, sesion1);
        compraPrevia.AgregarEntrada(sesion1.ObtenerAsientoSesion(b3), new SinDescuento());
        compraPrevia.Confirmar();

        _sesiones = new List<Sesion> { sesion1, sesion2, sesion3 };
    }

    // Método auxiliar por si tu compañera de xUnit o tú queréis buscar una sesión concreta por ID
    public Sesion ObtenerSesion(int id)
        => _sesiones.FirstOrDefault(s => s.Id == id)
           ?? throw new ArgumentException($"No existe la sesión con ID {id}.");
}