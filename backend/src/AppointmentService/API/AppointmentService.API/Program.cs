using AppointmentService.Application.Services;
using AppointmentService.Domain.Repositories;
using AppointmentService.Infrastructure.Data;
using AppointmentService.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Shared.Messaging.Configuration;
using Shared.Messaging.Extensions;

var builder = WebApplication.CreateBuilder(args);

// Configure database connection
var connectionString = "Host=localhost;Port=5432;Database=appointments_db;Username=healthadmin;Password=health123";
builder.Services.AddDbContext<AppointmentDbContext>(options =>
    options.UseNpgsql(connectionString));

// Register repositories
builder.Services.AddScoped<IAppointmentRepository, AppointmentRepository>();

// Register application services
builder.Services.AddScoped<AppointmentAppService>();

// Configure RabbitMQ
builder.Services.Configure<RabbitMqSettings>(options =>
{
    options.Host = "localhost";
    options.Port = 5672;
    options.Username = "admin";
    options.Password = "admin123";
    options.VirtualHost = "/";
});

// Register RabbitMQ EventBus
builder.Services.AddRabbitMqEventBus(builder.Configuration);

// Add controllers
builder.Services.AddControllers();

// Configure Swagger/OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Title = "Appointment Service API",
        Version = "v1",
        Description = "API for managing healthcare appointments with double-booking prevention"
    });
});

// Configure CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

// Configure port
builder.WebHost.UseUrls("http://localhost:5003");

var app = builder.Build();

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Appointment Service API V1");
        c.RoutePrefix = string.Empty; // Serve Swagger UI at the app's root
    });
}

app.UseCors("AllowAll");

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

// Ensure database is created
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<AppointmentDbContext>();
    dbContext.Database.EnsureCreated();
}

app.Run();
