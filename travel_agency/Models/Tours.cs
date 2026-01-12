using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace travel_agency.Models
{
    public enum AvailabilityStatus
    {
        [Display(Name = "Включено")]
        Enabled,

        [Display(Name = "Выключено")]
        Disabled
    }
    public class Tours
    {
        public int Id { get; set; }

        [Display(Name = "Название")]
        [Required(ErrorMessage = "Название обязательно")]
        public string? Title { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Дата начала")]
        [DisplayFormat(DataFormatString = "{0:dd.MM.yyyy}", ApplyFormatInEditMode = true)]
        public DateTime StartDate { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Дата окончания")]
        [DisplayFormat(DataFormatString = "{0:dd.MM.yyyy}", ApplyFormatInEditMode = true)]
        public DateTime EndDate { get; set; }

        [Display(Name = "Описание")]
        [StringLength(500, ErrorMessage = "Описание не должно превышать 500 символов")]
        public string? Description { get; set; }

        [Display(Name = "Стоимость")]
        [DataType(DataType.Currency)]
        [Column(TypeName = "decimal(16, 2)")]
        [Range(0.01, 1000000, ErrorMessage = "Стоимость должна быть от 0.01 до 1,000,000")]
        public decimal Price { get; set; }


        [Display(Name = "Доступность")]
        public AvailabilityStatus Availability { get; set; } = AvailabilityStatus.Enabled;
    }
}
