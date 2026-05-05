using System.Threading.Tasks;

namespace LeaveManagement.Services.Interfaces
{
    public interface ILeaveService
    {
        Task ApplyLeaveAsync(int employeeId, int days);
    }
}