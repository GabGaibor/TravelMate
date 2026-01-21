using Microsoft.AspNetCore.Mvc;
using TravelMate.Models; // Asegúrate de que esta línea esté presente

namespace TravelMate.Controllers;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        // Creamos la lista de datos que viste en tu diseño
        var destinos = new List<Destino>
        {
            new Destino { 
                Nombre = "Strip de Las Vegas", 
                Ubicacion = "Las Vegas, Nevada", 
                Puntuacion = 4.7, 
                ImagenUrl = "https://thumbs.dreamstime.com/b/paisaje-de-la-tira-de-las-vegas-48911562.jpg" 
            },
            new Destino { 
                Nombre = "Torre Eiffel", 
                Ubicacion = "París, Francia", 
                Puntuacion = 4.9, 
                ImagenUrl = "https://images.unsplash.com/photo-1511739001486-6bfe10ce785f?q=80&w=1000" 
            }
        };

        // VITAL: Pasa la lista 'destinos' dentro de los paréntesis de View()
        return View(destinos);
    }

    public IActionResult Detalles()
{
    // Por ahora cargamos datos fijos para la vista de detalles
    var detalle = new Destino { 
        Nombre = "Strip de Las Vegas", 
        Ubicacion = "Las Vegas, Nevada", 
        Puntuacion = 4.7, 
        ImagenUrl = "https://a.cdn-hotels.com/gdcs/production158/d1242/54f3fb53-7bc0-476a-a44c-a71016b30181.jpg" 
    };
    return View(detalle);
}
    public IActionResult Mapa()
{
    return View();
}

    public IActionResult Calendario()
{
    return View();
}
}