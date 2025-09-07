using System.Diagnostics;
using System.Threading.Tasks;
using MalanBrayanTaller2.Models;
using MalanBrayanTaller2.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
namespace MalanBrayanTaller2.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly PokemonService _pokemonService;

        public HomeController(ILogger<HomeController> logger, PokemonService pokemonService)
        {
            _logger = logger;
            _pokemonService = pokemonService;

        }
        // Acción para mostrar el listado de Pokémon con paginación y filtros
        public async Task<IActionResult> Index(int page = 1, int pageSize = 20, string? type = null)
        {
            var model = await _pokemonService.GetPokemonsPageAsync(page, pageSize, type);
            return View(model);
           
        }
        // Acción para mostrar los detalles de un Pokémon específico
        public async Task<IActionResult> Details(int id)
        {
            var pokemon = await _pokemonService.GetPokemonAsync(id);
            if (pokemon == null) return NotFound();
            return View(pokemon);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
