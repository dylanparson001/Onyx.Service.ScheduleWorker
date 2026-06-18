using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Text;

namespace Onyx.Service.ScheduleWorker.DataAccess.Repos
{
    public class UserRepo : IUserRepo
    {
        private string _connectionString = "";

        public UserRepo()
        {

        }

        private string GetDefaultConnection()
        {
            var configuration = new ConfigurationBuilder()
                    .SetBasePath(Directory.GetCurrentDirectory())
                    .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true)
                    .Build();

            return configuration["DefaultConnection"]!;

        }

        public async Task<List<EmployeeDb>> GetEmployees()
        {
            List<EmployeeDb> activeTechnicians = [];

            try
            {
                using var sqlConnection = new SqlConnection(GetDefaultConnection());


                await sqlConnection.OpenAsync();

                var sqlCommand = new SqlCommand(@"SELECT [Id]
                                                              ,[FirstName]
                                                              ,[LastName]
                                                              ,[Address]
                                                              ,[PhoneNumber]
                                                              ,[City]
                                                              ,[State]
                                                              ,[ZipCode]
                                                              ,[Email]
                                                              ,[HireDate]
                                                              ,[TerminationDate]
                                                              ,[Access]
                                                              ,[Role]
                                                              ,[Username]
                                                              ,[DaysAvailable]
                                                          FROM [OnyxDb].[dbo].[Employees]
                                                          WHERE Role = 'Technician' AND TerminationDate IS NULL", sqlConnection);

                await using var reader = await sqlCommand.ExecuteReaderAsync();

                if (reader.HasRows)
                {
                    while (await reader.ReadAsync())
                    {
                        long id = reader.Get<long, EmployeeColumns>(EmployeeColumns.Id);
                        string firstName = reader.Get<string, EmployeeColumns>(EmployeeColumns.FirstName)!;
                        string lastName = reader.Get<string, EmployeeColumns>(EmployeeColumns.LastName)!;
                        string address = reader.Get<string, EmployeeColumns>(EmployeeColumns.Address)!;
                        string phone = reader.Get<string, EmployeeColumns>(EmployeeColumns.PhoneNumber)!;
                        string city = reader.Get<string, EmployeeColumns>(EmployeeColumns.City)!;
                        string state = reader.Get<string, EmployeeColumns>(EmployeeColumns.State)!;
                        string zip = reader.Get<string, EmployeeColumns>(EmployeeColumns.ZipCode)!;
                        string email = reader.Get<string, EmployeeColumns>(EmployeeColumns.Email)!;
                        string username = reader.Get<string, EmployeeColumns>(EmployeeColumns.Username)!;
                        DateTime hiredDate = reader.Get<DateTime, EmployeeColumns>(EmployeeColumns.HireDate);
                        DateTime? terminationDate = reader.Get<DateTime, EmployeeColumns>(EmployeeColumns.TerminationDate);
                        string accessLevel = reader.Get<string, EmployeeColumns>(EmployeeColumns.Access)!;
                        string daysAvailable = reader.Get<string, EmployeeColumns>(EmployeeColumns.DaysAvailable)!;

                        AccessLevel level = Enum.Parse<AccessLevel>(accessLevel);

                        activeTechnicians.Add(new EmployeeDb()
                        {
                            Id = id,
                            FirstName = firstName,
                            LastName = lastName,
                            Address = address,
                            PhoneNumber = phone,
                            City = city,
                            State = state,
                            ZipCode = zip,
                            Email = email,
                            Username = username,
                            HireDate = hiredDate,
                            TerminationDate = terminationDate,
                            Access = level,
                            DaysAvailable = daysAvailable,
                        });
                    }
                }

                await sqlConnection.CloseAsync();
            }
            catch (Exception ex)
            {
                throw;
            }

            return activeTechnicians;
        }

    }
}
