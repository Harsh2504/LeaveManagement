using LeaveManagement.Repositories.Interfaces;
using LeaveManagement.Services.Interfaces;
using System;

namespace LeaveManagement.Services
{
    public class LeaveService : ILeaveService
    {
        private readonly ILeaveRepository _repository;

        public LeaveService(ILeaveRepository repository)
        {
            _repository = repository;
        }

        public async Task ApplyLeaveAsync(int employeeId, int days)
        {
            var balance = await _repository.GetLeaveBalance(employeeId);

            if (balance < days)
            {
                throw new InvalidOperationException("Not enough leave balance");
            }

            await _repository.InsertLeaveRequest(employeeId, days);
            await _repository.UpdateLeaveBalance(employeeId, days);

            Console.WriteLine($"Leave applied for employee {employeeId}");
        }
    }
}