using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace travel_agency.Models
{
    public enum Status
    {
        [Display(Name = "Новая")]
        New,

        [Display(Name = "Отклонена")]
        Rejected,

        [Display(Name = "Подтверждена")]
        Confirmed
    }

    public class Application
    {
        public int Id { get; set; }

        [Display(Name = "Имя")]
        [Required(ErrorMessage = "Имя обязательно")]
        public string? ClientName { get; set; }

        [Display(Name = "Номер телефона")]
        [Required(ErrorMessage = "Номер телефона обязателен")]
        [RegularExpression(@"^(\+7|8)[\s\-\.]?\(?\d{3}\)?[\s\-\.]?\d{3}[\s\-\.]?\d{2}[\s\-\.]?\d{2}$",
    ErrorMessage = "Формат: +7 (999) 123-45-67 или 8 (999) 123-45-67")]
        public string? PhoneNumber { get; set; }

        [Display(Name = "Тур")]
        public string? TourName { get; set; }  // На какой тур заявка

        [Display(Name = "Комментарий")]
        [StringLength(1000, ErrorMessage = "Комментарий не должен превышать 1000 символов")]
        public string? Comment { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Дата заявки")]
        [DisplayFormat(DataFormatString = "{0:dd.MM.yyyy HH:mm}", ApplyFormatInEditMode = true)]
        public DateTime ApplicationDate { get; set; } = DateTime.Now;

        [Display(Name = "Статус")]
        public Status ApplicationStatus { get; set; } = Status.New;
    }
}