using Onyx.Service.ScheduleWorker;
using Onyx.Service.ScheduleWorker.DataAccess.Interfaces;
using Onyx.Service.ScheduleWorker.DataAccess.Repos;

var builder = Host.CreateApplicationBuilder(args);

builder.Configuration
    .SetBasePath(AppContext.BaseDirectory)
    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);

builder.Services.AddWindowsService(options =>
{
    options.ServiceName = "OnyxScheduleWorker";
});

builder.Services.AddHostedService<Worker>();

builder.Services.AddSingleton<IUserRepo, UserRepo>();
builder.Services.AddSingleton<IScheduleRepo, ScheduleRepo>();

builder.Services.AddSingleton<ScheduleManager>();

var host = builder.Build();
host.Run();
