using Asp.Versioning.Conventions;
using Asp.Versioning;

using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Versioning.Conventions;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using PolicyMicroService.API.Middleware;
using PolicyMicroService.Application.DTOs;
using PolicyMicroService.Application.DTOs;
using PolicyMicroService.Application.Interfaces;
using PolicyMicroService.Application.Mapping;
using PolicyMicroService.Infrastructure.Data;
using PolicyMicroService.Infrastructure.Services;
using Serilog;
using System.Threading.RateLimiting;
using VersionByNamespaceConvention = Asp.Versioning.Conventions.VersionByNamespaceConvention;

var builder = WebApplication.CreateBuilder(args);




Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Information()
    .Enrich.FromLogContext()
    .WriteTo.Console()
    .WriteTo.File(
    "Logs/log.txt",
    rollingInterval: RollingInterval.Infinite,
    shared: true
    ).CreateLogger();

builder.Host.UseSerilog();
//ratelimiting
builder.Services.AddRateLimiter(options =>
{
    options.AddFixedWindowLimiter("fixed", opt =>
    {
        opt.PermitLimit = 5; // max 5 requests
        opt.Window = TimeSpan.FromSeconds(10); // per 10 seconds
        opt.QueueProcessingOrder = QueueProcessingOrder.OldestFirst;
        opt.QueueLimit = 2; // extra 2 requests wait in queue
    });
});

builder.Services.AddApiVersioning(options =>
{
    options.AssumeDefaultVersionWhenUnspecified = true;
    options.DefaultApiVersion = new Asp.Versioning.ApiVersion(1, 0);
    options.ReportApiVersions = true;
}).AddMvc(option => {
    option.Conventions.Add(new VersionByNamespaceConvention());
}).AddApiExplorer(option =>
{
    option.GroupNameFormat = "'v'V";
    option.SubstituteApiVersionInUrl = true;
});




builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler =
            System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
    });

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<ApplicationDbContext>(option =>
    option.UseSqlServer(builder.Configuration.GetConnectionString("dbconn")));

builder.Services.AddAutoMapper(typeof(DTOMapping));

// Register CustomerClient exactly like sir registered ManagerClient
builder.Services.AddHttpClient<CustomerClient>(client =>
{
    client.BaseAddress = new Uri(builder.Configuration["CustomerAddress"]
        ?? "http://localhost:5013");
});


builder.Services.AddHttpClient<PremiumClient>(option => {
    option.BaseAddress = new Uri(builder.Configuration["PremiumAddress"] ?? "http://localhost:5272");
});

builder.Services.AddScoped<IPolicyService, PolicyService>();
builder.Services.AddScoped<IPolicyTypeService, PolicyTypeService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseMiddleware<GlobalExceptionMiddleware>(); //middleware
app.UseMiddleware<RequestResponseLoggingMiddleware>(); //middleware
app.UseAuthorization();

app.UseRateLimiter();
app.MapControllers();
app.Run();