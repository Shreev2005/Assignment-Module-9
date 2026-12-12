using Serilog;
using StudentApi;

var builder = WebApplication.CreateBuilder(args);

// Ensure the log directory exists before the file sink starts writing.
Directory.CreateDirectory("logs");

Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Information()
    .Enrich.FromLogContext()
    .WriteTo.Console()
    .WriteTo.File(
        path: "logs/student-api-.txt",
        rollingInterval: RollingInterval.Day,
        retainedFileCountLimit: 14,
        shared: true)
    .CreateLogger();

builder.Host.UseSerilog();
builder.Services.AddControllers();

var app = builder.Build();
app.MapControllers();
app.Run();
