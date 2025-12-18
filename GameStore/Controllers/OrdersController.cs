using GameStore.Data;
using GameStore.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;

namespace GameStore.Controllers
{
    [Authorize]
    public class OrdersController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ILogger<OrdersController> _logger;

        public OrdersController(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager,
            ILogger<OrdersController> logger)
        {
            _context = context;
            _userManager = userManager;
            _logger = logger;
        }

        // GET: Orders/Create
        [HttpGet]
        public async Task<IActionResult> Create(int? gameId)
        {
            if (gameId == null)
            {
                _logger.LogWarning("Попытка создания заказа без указания gameId");
                return NotFound();
            }

            var game = await _context.Games.FindAsync(gameId);
            if (game == null)
            {
                _logger.LogWarning($"Игра с ID {gameId} не найдена");
                return NotFound();
            }

            ViewBag.Game = game;

            // Получаем данные пользователя
            var user = await _userManager.GetUserAsync(User);
            var model = new OrderViewModel
            {
                GameId = gameId.Value, // Устанавливаем GameId
                CustomerName = user?.FullName ?? User.Identity?.Name ?? "",
                Phone = user?.PhoneNumber ?? "",
                Email = user?.Email ?? "",
                Address = user?.Address ?? ""
            };

            return View(model);
        }

        // POST: Orders/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(OrderViewModel model)
        {
            _logger.LogInformation($"Начало оформления заказа. GameId: {model.GameId}");

            if (ModelState.IsValid)
            {
                try
                {
                    // Получаем текущего пользователя
                    var user = await _userManager.GetUserAsync(User);
                    if (user == null)
                    {
                        _logger.LogWarning("Пользователь не найден при создании заказа");
                        return Challenge();
                    }

                    // Получаем игру
                    var game = await _context.Games.FindAsync(model.GameId);
                    if (game == null)
                    {
                        _logger.LogError($"Игра с ID {model.GameId} не найдена");
                        return NotFound();
                    }

                    // Создаем новый заказ
                    var newOrder = new Order
                    {
                        UserId = user.Id,
                        OrderDate = DateTime.Now,
                        CustomerName = model.CustomerName,
                        Address = model.Address,
                        Phone = model.Phone,
                        Email = model.Email,
                        TotalAmount = game.Price,
                        Status = "Новый"
                    };

                    // Добавляем заказ в контекст
                    _context.Orders.Add(newOrder);

                    // Сохраняем, чтобы получить Id заказа
                    await _context.SaveChangesAsync();

                    // Создаем элемент заказа
                    var orderItem = new OrderItem
                    {
                        OrderId = newOrder.Id,
                        GameId = model.GameId,
                        Quantity = 1,
                        Price = game.Price
                    };

                    _context.OrderItems.Add(orderItem);
                    await _context.SaveChangesAsync();

                    _logger.LogInformation($"Заказ #{newOrder.Id} успешно создан для пользователя {model.CustomerName}");

                    return RedirectToAction(nameof(OrderSuccess), new { id = newOrder.Id });
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, $"Ошибка при создании заказа для игры {model.GameId}");
                    ModelState.AddModelError("", "Произошла ошибка при оформлении заказа. Пожалуйста, попробуйте еще раз.");
                }
            }
            else
            {
                var errors = string.Join(", ", ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage));
                _logger.LogWarning($"Модель невалидна. Ошибки: {errors}");
            }

            // Если невалидно, загружаем игру снова
            var gameForView = await _context.Games.FindAsync(model.GameId);
            if (gameForView != null)
            {
                ViewBag.Game = gameForView;
            }

            return View(model);
        }

        public async Task<IActionResult> OrderSuccess(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var order = await _context.Orders
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.Game)
                .FirstOrDefaultAsync(o => o.Id == id);

            if (order == null)
            {
                return NotFound();
            }

            return View(order);
        }

        public async Task<IActionResult> MyOrders()
        {
            var userId = _userManager.GetUserId(User);

            if (string.IsNullOrEmpty(userId))
            {
                return Challenge();
            }

            var orders = await _context.Orders
                .Where(o => o.UserId == userId)
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.Game)
                .OrderByDescending(o => o.OrderDate)
                .ToListAsync();

            return View(orders);
        }

        [HttpGet]
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var order = await _context.Orders
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.Game)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (order == null)
            {
                return NotFound();
            }

            return View(order);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancel(int id)
        {
            var order = await _context.Orders.FindAsync(id);
            if (order != null)
            {
                order.Status = "Отменен";
                await _context.SaveChangesAsync();
                _logger.LogInformation($"Заказ #{id} отменен пользователем {User.Identity?.Name}");
            }

            return RedirectToAction(nameof(MyOrders));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Pay(int id)
        {
            var order = await _context.Orders.FindAsync(id);
            if (order != null)
            {
                order.Status = "Оплачен";
                await _context.SaveChangesAsync();
                _logger.LogInformation($"Заказ #{id} отмечен как оплаченный пользователем {User.Identity?.Name}");
            }

            return RedirectToAction(nameof(MyOrders));
        }
    }
}