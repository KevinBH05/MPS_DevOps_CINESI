namespace CineSi.Tests;

public class CineServiceTests
{
    [Fact]
    public void Constructor_CreaLasTresSesionesConfiguradas()
    {
        var servicio = new CineService();

        Assert.Equal(3, servicio.Sesiones.Count);
        Assert.Equal(new[] { 1, 2, 3 }, servicio.Sesiones.Select(sesion => sesion.Id));
        Assert.Equal(
            new[] { "Avengers: Doomsday", "Pesadilla antes de Navidad", "Klaus" },
            servicio.Sesiones.Select(sesion => sesion.Pelicula.Titulo));
        Assert.Equal(
            new[] { 165, 76, 96 },
            servicio.Sesiones.Select(sesion => sesion.Pelicula.DuracionMin));
        Assert.Equal(
            new[] { new TimeSpan(18, 0, 0), new TimeSpan(20, 30, 0), new TimeSpan(22, 0, 0) },
            servicio.Sesiones.Select(sesion => sesion.Inicio.TimeOfDay));
        Assert.Equal(new[] { 200, 50, 50 }, servicio.Sesiones.Select(sesion => sesion.Sala.Capacidad()));
    }

    [Fact]
    public void Constructor_DejaVendidaLaButacaB3DeLaPrimeraSesion()
    {
        var servicio = new CineService();
        var sesion = servicio.ObtenerSesion(1);

        Assert.Equal(EstadoAsiento.Vendido, sesion.ObtenerAsientoSesion(
            sesion.Sala.ObtenerAsiento('B', 3)).Estado);
        Assert.All(
            sesion.ObtenerMapa().Where(asiento => asiento.Asiento.Etiqueta() != "B3"),
            asiento => Assert.Equal(EstadoAsiento.Libre, asiento.Estado));
    }

    [Fact]
    public void ObtenerSesion_DevuelveLaSesionConElIdIndicado()
    {
        var servicio = new CineService();

        var sesion = servicio.ObtenerSesion(2);

        Assert.Same(servicio.Sesiones[1], sesion);
        Assert.Equal(2, sesion.Id);
    }

    [Fact]
    public void ObtenerSesion_ConIdInexistenteLanzaArgumentException()
    {
        var servicio = new CineService();

        var excepcion = Assert.Throws<ArgumentException>(() => servicio.ObtenerSesion(99));

        Assert.Equal("No existe la sesión con ID 99.", excepcion.Message);
    }
}
