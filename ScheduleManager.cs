using Microsoft.Data.SqlClient;
using Onyx.Service.ScheduleWorker.DataAccess;
using System;
using System.Collections.Generic;
using System.Data.SqlTypes;
using System.Text;

namespace Onyx.Service.ScheduleWorker
{
    public class ScheduleManager
    {
        private readonly IUserRepo _userRepo;
        public ScheduleManager(IUserRepo userRepo)
        {
            _userRepo = userRepo;
        }


        public async Task AddWeeklySchedules()
        {
            try
            {
                DayOfWeek today = DateTime.Today.DayOfWeek;

                // Only automatically set schedule for technicians the Sunday of each week
                if (today != DayOfWeek.Sunday)
                    return;

                List<EmployeeDb> employees = await GetEmployees();


                foreach (var employee in employees)
                {
                    List<DateTime> datesToBeScheduled = [];

                    var employeesDaysAvailable = employee.DaysAvailable;

                    // Employee does not have any availability, do not automatically schedule 
                    if (string.IsNullOrEmpty(employeesDaysAvailable))
                    {
                        continue;
                    }

                    string[] daysAvailable = employeesDaysAvailable.Split(',');

                    DateTime todaysDate = DateTime.Today;

                    foreach (string day in daysAvailable)
                    {
                        DateTime dateToAdd = day switch
                        {
                            "M" => DateTime.Today.AddDays(1),
                            "T" => DateTime.Today.AddDays(2),
                            "W" => DateTime.Today.AddDays(3),
                            "TH" => DateTime.Today.AddDays(4),
                            "F" => DateTime.Today.AddDays(5),
                            "S" => DateTime.Today.AddDays(6),
                            _ => DateTime.MinValue
                        };

                        datesToBeScheduled.Add(dateToAdd);
                    }

                    // TODO: Insert scheduled days into SQL
                }


            }
            catch (Exception ex)
            {

            }
        }


        private async Task<List<EmployeeDb>> GetEmployees()
        {
            List<EmployeeDb> employees = [];

            try
            {
                employees = await _userRepo.GetEmployees();

            }
            catch (Exception ex)
            {

            }
            return employees;
        }


    }
}
