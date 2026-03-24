using AppointmentBookingAPI.Models;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Logging;
using AppointmentBookingAPI.Repositories;

namespace AppointmentBookingAPI.Services
{
    public class AppointmentService
    {
        private readonly string _connectionString;
        private readonly ILogger<AppointmentService> _logger;
        private readonly IAppointmentRepository _repo;

        public AppointmentService(IAppointmentRepository repo, ILogger<AppointmentService> logger)
        {
            _repo = repo;
            _logger = logger;
        }

        public List<Appointment> GetAppointments()
        {
            _logger.LogInformation("Fetching appointments");

            try
            {
                return _repo.GetAppointments();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching appointments");
                throw;
            }
        }


        public void AddAppointment(Appointment appt)
        {
            _logger.LogInformation("Adding appointment");

            try
            {
                _repo.AddAppointment(appt);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error adding appointment");
                throw;
            }
        }

        public void UpdateAppointment(int id, Appointment appt)
        {
            _repo.UpdateAppointment(id, appt);
        }

        public void DeleteAppointment(int id)
        {
            _repo.DeleteAppointment(id);
        }
    }
}
