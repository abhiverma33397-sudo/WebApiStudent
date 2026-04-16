using Microsoft.EntityFrameworkCore;
using WebApiStudent.Data;
using WebApiStudent.Repository.CityRepo;
using WebApiStudent.Repository.CountryRepo;
using WebApiStudent.Repository.ProfileRepo;
using WebApiStudent.Repository.StateRepo;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Database configuration
builder.Services.AddDbContext<DataContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")));

// Dependency Injection for repositories
builder.Services.AddScoped<ICityRepo, CityRepo>();
builder.Services.AddScoped<IStateRepo, StateRepo>();
builder.Services.AddScoped<ICountryRepo, CountryRepo>();
builder.Services.AddScoped<IProfileRepo, ProfileRepo>();

var app = builder.Build();

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
   app.MapOpenApi();
}

app.UseSwagger();
app.UseSwaggerUI(); 
app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();