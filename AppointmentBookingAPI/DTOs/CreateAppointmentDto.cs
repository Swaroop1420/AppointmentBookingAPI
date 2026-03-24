using System.ComponentModel.DataAnnotations;

namespace AppointmentBookingAPI.DTOs
{
    public class CreateAppointmentDto
    {
        [Required]
        public string Name { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        public DateTime AppointmentDate { get; set; }
    }
}