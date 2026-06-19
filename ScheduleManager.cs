using Microsoft.Data.SqlClient;
using Onyx.Service.ScheduleWorker.DataAccess.Interfaces;
using Onyx.Service.ScheduleWorker.DataAccess.Models;
using System;
using System.Collections.Generic;
using System.Data.SqlTypes;
using System.Text;
using static System.Net.Mime.MediaTypeNames;

namespace Onyx.Service.ScheduleWorker
{
    public class ScheduleManager
    {
        private readonly IUserRepo _userRepo;
        private readonly IScheduleRepo _scheduleRepo;
        private readonly ILogger<ScheduleManager> _logger;

        public ScheduleManager(IUserRepo userRepo, IScheduleRepo scheduleRepo, ILogger<ScheduleManager> logger)
        {
            _userRepo = userRepo;
            _scheduleRepo = scheduleRepo;
            _logger = logger;
        }


        public async Task AddWeeklySchedules()
        {
            try
            {
                DayOfWeek today = DateTime.Today.DayOfWeek;

                // Only automatically set schedule for technicians the Sunday of each week
                if (today != DayOfWeek.Sunday)
                    return;

                List<DateTime> daysOfThisWeek =
                [
                    DateTime.Today.AddDays(1),
                    DateTime.Today.AddDays(2),
                    DateTime.Today.AddDays(3),
                    DateTime.Today.AddDays(4),
                    DateTime.Today.AddDays(5),
                    DateTime.Today.AddDays(6),
                    DateTime.Today.AddDays(7),
                ];

                List<EmployeeDb> employees = await GetEmployees();


                foreach (var employee in employees)
                {
                    string datesToBeScheduled = "";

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
                            "M" => daysOfThisWeek.FirstOrDefault(x => x.DayOfWeek == DayOfWeek.Monday),
                            "T" => daysOfThisWeek.FirstOrDefault(x => x.DayOfWeek == DayOfWeek.Tuesday),
                            "W" => daysOfThisWeek.FirstOrDefault(x => x.DayOfWeek == DayOfWeek.Wednesday),
                            "TH" => daysOfThisWeek.FirstOrDefault(x => x.DayOfWeek == DayOfWeek.Thursday),
                            "F" => daysOfThisWeek.FirstOrDefault(x => x.DayOfWeek == DayOfWeek.Friday),
                            "S" => daysOfThisWeek.FirstOrDefault(x => x.DayOfWeek == DayOfWeek.Saturday),
                            "SU" => daysOfThisWeek.FirstOrDefault(x => x.DayOfWeek == DayOfWeek.Sunday),
                            _ => DateTime.MinValue
                        };

                        if (dateToAdd == DateTime.MinValue)
                        {
                            continue;
                        }
                        datesToBeScheduled += $"{dateToAdd:d},";
                    }

                    await _scheduleRepo.AddWeeklySchedule(employee.Id, datesToBeScheduled[..^1]);
                }


            }
            catch (Exception ex)
            {
                _logger.LogError($"ScheduleManager.AddWeeklySchedules Error: {ex.Message}");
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
                _logger.LogError($"ScheduleManager.GetEmployees Error: {ex.Message}");

            }
            return employees;
        }


    }
}
