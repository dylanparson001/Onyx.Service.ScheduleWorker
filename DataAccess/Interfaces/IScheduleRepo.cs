using System;
using System.Collections.Generic;
using System.Text;

namespace Onyx.Service.ScheduleWorker.DataAccess.Interfaces
{
    public interface IScheduleRepo
    {
        Task AddWeeklySchedule(long techId, string weeklySchedules);
    }
}
