using System.ComponentModel.DataAnnotations;

namespace GameStore.Models
{
    public class ProfileViewModel
    {
        [EmailAddress]
        [Display(Name = "Email")]
        public string Email { get; set; }

        [Display(Name = "Полное имя")]
        public string FullName { get; set; }

        [Display(Name = "Адрес")]
        public string Address { get; set; }

        [Phone(ErrorMessage = "Неверный формат телефона")]
        [Display(Name = "Телефон")]
        public string PhoneNumber { get; set; }
    }
}