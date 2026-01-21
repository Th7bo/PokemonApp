using Microsoft.AspNetCore.Mvc;
using PokemonApp.AppLogic;
using PokemonApp.Web.Models;
using System.Diagnostics;

namespace PokemonApp.Web.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IPokemonRepository _pokemonRepository;

        public HomeController(ILogger<HomeController> logger, IPokemonRepository pokemonRepository)
        {
            _logger = logger;
            _pokemonRepository = pokemonRepository;
        }

        public IActionResult Index()
        {
            return View(_pokemonRepository.GetAll());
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
