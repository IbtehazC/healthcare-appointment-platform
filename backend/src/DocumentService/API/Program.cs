using DocumentService.Application.Interfaces;
using DocumentService.Application.Services;
using DocumentService.Domain.Interfaces;
using DocumentService.Infrastructure.Data;
using DocumentService.Infrastructure.Repositories;
using DocumentService.Infrastructure.Storage;
using Microsoft.EntityFrameworkCore;
using Minio;
using Shared.Messaging.Configuration;
using Shared.Messaging.Extensions;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var connectionString = "Host=localhost;Port=5432;Database=documents_db;Username=healthadmin;Password=health123";
builder.Services.AddDbContext<DocumentDbContext>(options =>
    options.UseNpgsql(connectionString));

builder.Services.AddSingleton<IMinioClient>(sp =>
{
    return new MinioClient()
        .WithEndpoint("localhost:9000")
        .WithCredentials("minioadmin", "minioadmin123")
        .WithSSL(false)
        .Build();
});

builder.Services.AddScoped<IDocumentRepository, DocumentRepository>();
builder.Services.AddScoped<IMinioStorageService, MinioStorageService>();
builder.Services.AddScoped<DocumentAppService>();

builder.Services.Configure<RabbitMqSettings>(options =>
{
    options.Host = "localhost";
    options.Port = 5672;
    options.Username = "admin";
    options.Password = "admin123";
    options.VirtualHost = "/";
});
builder.Services.AddRabbitMqEventBus(builder.Configuration);

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader();
    });
});

builder.WebHost.UseUrls("http://localhost:5004");

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("AllowAll");
app.UseAuthorization();
app.MapControllers();

using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<DocumentDbContext>();
    dbContext.Database.EnsureCreated();
}

app.Run();
