using Onyx.Service.ScheduleWorker.DataAccess.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Onyx.Service.ScheduleWorker.DataAccess.Interfaces
{
    public interface IUserRepo
    {
        Task<List<EmployeeDb>> GetEmployees();
    }
}
