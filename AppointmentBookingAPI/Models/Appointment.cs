using System.ComponentModel.DataAnnotations;

namespace AppointmentBookingAPI.Models
{
    public class Appointment
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        public DateTime AppointmentDate { get; set; }
    }
}