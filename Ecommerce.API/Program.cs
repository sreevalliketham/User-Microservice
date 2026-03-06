using eCommerce.Core;
using eCommerce.Core.Mappers;
using eCommerce.Infra;
using eCommerce.Infrastructure;
using eCommerce.Infrastructure.DbContext;
using Ecommerce.API.Middlewares;
using FluentValidation.AspNetCore;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

// Add Infrastructure & Core services
builder.Services.AddInfrastructure();
builder.Services.AddCore();

// Controllers
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters
            .Add(new JsonStringEnumConverter());
    });

// Swagger ✅ (MISSING BEFORE)
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// AutoMapper
builder.Services.AddAutoMapper(typeof(ApplicationUserMappingProfile).Assembly);

// Dapper
builder.Services.AddScoped<DapperDbContext>();

// FluentValidation
builder.Services.AddFluentValidationAutoValidation();
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngular",
        policy =>
        {
            policy.WithOrigins("http://localhost:4200")
                  .AllowAnyHeader()
                  .AllowAnyMethod();
        });
});
builder.Configuration.AddEnvironmentVariables();
var app = builder.Build();

// Swagger middleware ✅ (MISSING BEFORE)
//if (app.Environment.IsDevelopment())
//{
    app.UseSwagger();
    app.UseSwaggerUI();
//}

// Global Exception Middleware
app.UseExceptionHandlingMiddleware();

// Routing
app.UseRouting();
app.UseCors("AllowAngular");
// Auth
app.UseAuthentication();
app.UseAuthorization();

// Map controllers
app.MapControllers();

app.Run();
