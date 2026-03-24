using AppointmentBookingAPI.Models;
using Microsoft.Data.SqlClient;

namespace AppointmentBookingAPI.Repositories
{
    public class AppointmentRepository : IAppointmentRepository
    {
        private readonly string _connectionString;

        public AppointmentRepository(IConfiguration config)
        {
            _connectionString = config.GetConnectionString("DefaultConnection");
        }

        public List<Appointment> GetAppointments()
        {
            var list = new List<Appointment>();

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();

                string query = "SELECT * FROM Appointments";
                SqlCommand cmd = new SqlCommand(query, conn);
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    list.Add(new Appointment
                    {
                        Id = (int)reader["Id"],
                        Name = reader["Name"].ToString(),
                        Email = reader["Email"].ToString(),
                        AppointmentDate = (DateTime)reader["AppointmentDate"]
                    });
                }
            }

            return list;
        }

        public void AddAppointment(Appointment appt)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();

                string query = "INSERT INTO Appointments (Name, Email, AppointmentDate) VALUES (@Name, @Email, @Date)";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Name", appt.Name);
                cmd.Parameters.AddWithValue("@Email", appt.Email);
                cmd.Parameters.AddWithValue("@Date", appt.AppointmentDate);

                cmd.ExecuteNonQuery();
            }
        }


        public void UpdateAppointment(int id, Appointment appt)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();

                string query = "UPDATE Appointments SET Name=@Name, Email=@Email, AppointmentDate=@Date WHERE Id=@Id";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Id", id);
                cmd.Parameters.AddWithValue("@Name", appt.Name);
                cmd.Parameters.AddWithValue("@Email", appt.Email);
                cmd.Parameters.AddWithValue("@Date", appt.AppointmentDate);

                cmd.ExecuteNonQuery();
            }
        }

        public void DeleteAppointment(int id)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();

                string query = "DELETE FROM Appointments WHERE Id=@Id";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Id", id);

                cmd.ExecuteNonQuery();
            }
        }
    }
}