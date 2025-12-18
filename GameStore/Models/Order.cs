using System.ComponentModel.DataAnnotations;

namespace GameStore.Models
{
    public class Order
    {
        public int Id { get; set; }

        [Required]
        public string UserId { get; set; }

        [Display(Name = "Дата заказа")]
        public DateTime OrderDate { get; set; }

        [Required(ErrorMessage = "Имя обязательно")]
        [Display(Name = "Имя")]
        public string CustomerName { get; set; }

        [Required(ErrorMessage = "Адрес обязателен")]
        [Display(Name = "Адрес")]
        public string Address { get; set; }

        [Required(ErrorMessage = "Телефон обязателен")]
        [Phone(ErrorMessage = "Неверный формат телефона")]
        [Display(Name = "Телефон")]
        public string Phone { get; set; }

        [EmailAddress(ErrorMessage = "Неверный формат email")]
        [Display(Name = "Email")]
        public string Email { get; set; }

        [Display(Name = "Общая сумма")]
        public decimal TotalAmount { get; set; }

        [Display(Name = "Статус заказа")]
        public string Status { get; set; } = "Новый";

        // Навигационные свойства
        public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
    }

    public class OrderItem
    {
        public int Id { get; set; }
        public int OrderId { get; set; }
        public int GameId { get; set; }

        [Display(Name = "Количество")]
        public int Quantity { get; set; } = 1;

        [Display(Name = "Цена")]
        public decimal Price { get; set; }

        // Навигационные свойства
        public Order Order { get; set; }
        public Game Game { get; set; }
    }
}