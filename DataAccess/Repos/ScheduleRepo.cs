using Microsoft.Data.SqlClient;
using Onyx.Service.ScheduleWorker.DataAccess.Interfaces;

namespace Onyx.Service.ScheduleWorker.DataAccess.Repos
{
    public class ScheduleRepo : IScheduleRepo
    {
        private string _connectionString;

        public ScheduleRepo(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

        }
        public async Task AddWeeklySchedule(long techId, string weeklySchedules)
        {
            try
            {
                using var sqlConnection = new SqlConnection(_connectionString);

                await sqlConnection.OpenAsync();

                string query = @$"INSERT INTO 
                                      EmployeeSchedules (EmployeeId, ScheduledDates)
                                      VALUES (@EmpId, @WeeklySchedules);";

                using var sqlCommand = new SqlCommand(query, sqlConnection);

                sqlCommand.Parameters.AddWithValue("@EmpId", techId);
                sqlCommand.Parameters.AddWithValue("@WeeklySchedules", weeklySchedules);

                await sqlCommand.ExecuteNonQueryAsync();

                await sqlConnection.CloseAsync();
            }
            catch (Exception ex)
            {
                throw;
            }
        }
    }
}
