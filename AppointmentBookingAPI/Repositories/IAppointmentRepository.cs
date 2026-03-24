using AppointmentBookingAPI.Models;

namespace AppointmentBookingAPI.Repositories
{
    public interface IAppointmentRepository
    {
        List<Appointment> GetAppointments();
        void AddAppointment(Appointment appt);
        void UpdateAppointment(int id, Appointment appt);
        void DeleteAppointment(int id);
    }
}