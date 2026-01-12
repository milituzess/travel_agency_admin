using System.ComponentModel.DataAnnotations;

namespace travel_agency.Models
{
    public class Team
    {
        public int Id { get; set; }

        [Display(Name = "ФИО")]
        [Required(ErrorMessage = "ФИО обязательно")]
        [StringLength(100, ErrorMessage = "ФИО не должно превышать 100 символов")]
        public string? FullName { get; set; }

        [Display(Name = "Должность")]
        [Required(ErrorMessage = "Должность обязательна")]
        [StringLength(50, ErrorMessage = "Должность не должна превышать 50 символов")]
        public string? Position { get; set; }

        [Display(Name = "Описание")]
        [StringLength(500, ErrorMessage = "Описание не должно превышать 500 символов")]
        public string? Description { get; set; }

        [Display(Name = "Email")]
        [EmailAddress(ErrorMessage = "Некорректный email адрес")]
        [Required(ErrorMessage = "Email обязателен")]
        public string? Email { get; set; }

        [Display(Name = "Номер телефона")]
        [Phone(ErrorMessage = "Некорректный номер телефона")]
        [Required(ErrorMessage = "Номер телефона обязателен")]
        public string? PhoneNumber { get; set; }

        //[Display(Name = "Фото")]
        //public string? PhotoUrl { get; set; } // Путь к файлу с фото
    }
}