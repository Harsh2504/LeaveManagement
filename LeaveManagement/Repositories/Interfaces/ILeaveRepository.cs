using System.Threading.Tasks;

namespace LeaveManagement.Repositories.Interfaces
{
    public interface ILeaveRepository
    {
        Task<int> GetLeaveBalance(int employeeId);
        Task InsertLeaveRequest(int employeeId, int days);
        Task UpdateLeaveBalance(int employeeId, int days);
    }
}