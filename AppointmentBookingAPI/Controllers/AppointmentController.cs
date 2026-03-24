using AppointmentBookingAPI.DTOs;
using AppointmentBookingAPI.Models;
using AppointmentBookingAPI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AppointmentBookingAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class AppointmentController : ControllerBase
    {
        private readonly AppointmentService _service;

        public AppointmentController(AppointmentService service)
        {
            _service = service;
        }

        [Authorize]
        [HttpGet]
        public IActionResult GetAppointments()
        {
            var data = _service.GetAppointments();
            return Ok(data);
        }


        [Authorize(Roles = "Admin")]
        [HttpPost]
        public IActionResult AddAppointment(CreateAppointmentDto dto)
        {
            var appt = new Appointment
            {
                Name = dto.Name,
                Email = dto.Email,
                AppointmentDate = dto.AppointmentDate
            };

            _service.AddAppointment(appt);
            return Ok("Appointment added successfully");
        }

        [HttpPut("{id}")]
        public IActionResult UpdateAppointment(int id, CreateAppointmentDto dto)
        {
            var appt = new Appointment
            {
                Name = dto.Name,
                Email = dto.Email,
                AppointmentDate = dto.AppointmentDate
            };

            _service.UpdateAppointment(id, appt);

            return Ok("Updated successfully");
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteAppointment(int id)
        {
            _service.DeleteAppointment(id);

            return Ok("Deleted successfully");
        }
    }
}