using System;
using System.Collections.Generic;
using System.Text;

namespace Onyx.Service.ScheduleWorker.DataAccess
{
    public interface IUserRepo
    {
        Task<List<EmployeeDb>> GetEmployees();
    }
}
