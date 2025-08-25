using System.ComponentModel.DataAnnotations;

namespace MVC_ModelsDZ.Models
{
    public class Appointment
    {
        [Required(ErrorMessage = "Введите имя")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Введите адрес электронной почты")]
        [EmailAddress(ErrorMessage = "Неверный формат email")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Введите номер телефона")]
        [Phone(ErrorMessage = "Неверный формат телефона")]
        public string Phone { get; set; }

        [Required(ErrorMessage = "Укажите причину приема")]
        [StringLength(200, ErrorMessage = "Причина не может быть длиннее 200 символов")]
        public string Reason { get; set; }

        [Required]
        public DateTime AppointmentDate { get; set; }
    }
}
