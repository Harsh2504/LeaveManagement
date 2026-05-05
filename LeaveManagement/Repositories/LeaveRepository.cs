using LeaveManagement.Data;
using LeaveManagement.Repositories.Interfaces;
using Microsoft.Data.SqlClient;
using System.Threading.Tasks;

namespace LeaveManagement.Repositories
{
    public class LeaveRepository : ILeaveRepository
    {
        private readonly DbConnectionFactory _connectionFactory;

        public LeaveRepository(DbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public async Task<int> GetLeaveBalance(int employeeId)
        {
            using var connection = _connectionFactory.CreateConnection();
            await connection.OpenAsync();

            var command = new SqlCommand(
                "SELECT LeaveBalance FROM Employees WHERE Id = @Id",
                connection);

            command.Parameters.AddWithValue("@Id", employeeId);

            return (int)await command.ExecuteScalarAsync();
        }

        public async Task InsertLeaveRequest(int employeeId, int days)
        {
            using var connection = _connectionFactory.CreateConnection();
            await connection.OpenAsync();

            var command = new SqlCommand(
                "INSERT INTO LeaveRequests(EmployeeId, Days) VALUES(@EmpId, @Days)",
                connection);

            command.Parameters.AddWithValue("@EmpId", employeeId);
            command.Parameters.AddWithValue("@Days", days);

            await command.ExecuteNonQueryAsync();
        }

        public async Task UpdateLeaveBalance(int employeeId, int days)
        {
            using var connection = _connectionFactory.CreateConnection();
            await connection.OpenAsync();

            var command = new SqlCommand(
                "UPDATE Employees SET LeaveBalance = LeaveBalance - @Days WHERE Id = @Id",
                connection);

            command.Parameters.AddWithValue("@Days", days);
            command.Parameters.AddWithValue("@Id", employeeId);

            await command.ExecuteNonQueryAsync();
        }
    }
}