using GameStore.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GameStore.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<HomeController> _logger;

        public HomeController(ApplicationDbContext context, ILogger<HomeController> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<IActionResult> Index()
        {
            var featuredGames = await _context.Games
                .Where(g => g.InStock)
                .OrderByDescending(g => g.ReleaseDate)
                .Take(4)
                .ToListAsync();

            return View(featuredGames);
        }

        public IActionResult About()
        {
            return View();
        }

        public async Task<IActionResult> Games(string genre = null)
        {
            var gamesQuery = _context.Games.AsQueryable();

            if (!string.IsNullOrEmpty(genre))
            {
                gamesQuery = gamesQuery.Where(g => g.Genre == genre);
            }

            var games = await gamesQuery.Where(g => g.InStock).ToListAsync();

            ViewBag.Genres = await _context.Games
                .Select(g => g.Genre)
                .Distinct()
                .ToListAsync();

            return View(games);
        }

        public async Task<IActionResult> GameDetails(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var game = await _context.Games
                .FirstOrDefaultAsync(m => m.Id == id);

            if (game == null)
            {
                return NotFound();
            }

            // Получаем похожие игры (того же жанра, кроме текущей)
            var similarGames = await _context.Games
                .Where(g => g.Genre == game.Genre && g.Id != game.Id && g.InStock)
                .OrderBy(g => Guid.NewGuid()) // Случайный порядок
                .Take(3)
                .ToListAsync();

            ViewBag.SimilarGames = similarGames;

            return View(game);
        }
    }
}