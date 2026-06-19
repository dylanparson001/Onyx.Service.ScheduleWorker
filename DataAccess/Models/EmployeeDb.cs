using Onyx.Service.ScheduleWorker.DataAccess.Enums;

namespace Onyx.Service.ScheduleWorker.DataAccess.Models
{
    public class EmployeeDb : ContactDb
    {
        public string Username { get; set; } = "";
        public DateTime HireDate { get; set; }
        public DateTime? TerminationDate { get; set; }
        public AccessLevel Access { get; set; }
        public string DaysAvailable { get; set; } = "";

    }
}
