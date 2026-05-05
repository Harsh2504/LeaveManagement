using LeaveManagement.Data;
using LeaveManagement.Repositories;
using LeaveManagement.Repositories.Interfaces;
using LeaveManagement.Services;
using LeaveManagement.Services.Interfaces;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddSingleton<DbConnectionFactory>();
builder.Services.AddScoped<ILeaveRepository, LeaveRepository>();
builder.Services.AddScoped<ILeaveService, LeaveService>();

var app = builder.Build();

app.MapControllers();

app.Run();