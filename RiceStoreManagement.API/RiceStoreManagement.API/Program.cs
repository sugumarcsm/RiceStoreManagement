using AutoMapper;
using Microsoft.EntityFrameworkCore;
using RiceStoreManagement.API.Data;
using RiceStoreManagement.API.Mappings;
using RiceStoreManagement.API.Mappings.Base;
using RiceStoreManagement.API.Middleware;


using System.Text.Json.Serialization;


var builder = WebApplication.CreateBuilder(args);

// ============================================================
// 🔹 1️⃣  Logging Configuration (Production-Ready)
// ============================================================
builder.Logging.ClearProviders();
builder.Logging.AddConsole();
builder.Logging.AddDebug();

// ============================================================
// 🔹 2️⃣  Add Services
// ============================================================

// Add DbContext (PostgreSQL)
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection"))
);
;
//// Add HttpContextAccessor (for auditing in BaseEntity)
builder.Services.AddHttpContextAccessor();

builder.Services.AddApplicationMappings();


// Add Controllers with advanced JSON settings
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
        options.JsonSerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;
        options.JsonSerializerOptions.WriteIndented = true;
    });

// ============================================================
// 🔹 3️⃣  Dependency Injection (Repositories & Services)
// ============================================================


// (Later you can add: IOrderService, ICustomerService, etc.)

// ============================================================
// 🔹 4️⃣  Build the Application
// ============================================================
var app = builder.Build();

// 🔍 Optional Diagnostic Logging (only in dev)
if (app.Environment.IsDevelopment())
{
    using var scope = app.Services.CreateScope();
    var mapper = scope.ServiceProvider.GetRequiredService<IMapper>();
    var logger = scope.ServiceProvider.GetRequiredService<ILoggerFactory>().CreateLogger("MappingDiagnostics");

    MappingDiagnosticReporter.Report(mapper, logger);
}
// ============================================================
// 🔹 5️⃣  Middleware Pipeline
// ============================================================

// Global Exception Middleware (Custom)
app.UseMiddleware<ExceptionMiddleware>();

// Enforce HTTPS
app.UseHttpsRedirection();

// Enable Authorization (JWT/Future)
app.UseAuthorization();

// Map Controllers
app.MapControllers();

// ============================================================
// 🔹 6️⃣  Run Application
// ============================================================
app.Run();
