using api.Data;
using api.Services;
using api.Repository;
using Microsoft.EntityFrameworkCore;
using api.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddDbContext<AppDbContext>(options => options.UseSqlite(builder.Configuration.GetConnectionString("DatabaseConnection")));

builder.Services.AddScoped<IContactRepository, ContactRepository>();
builder.Services.AddScoped<IContactServices, ContactServices>();
builder.Services.AddScoped<IMainRepository, MainRepository>(); 
builder.Services.AddScoped<IMainServices, MainServices>(); 

builder.Services.AddScoped<IPersonalRepository, PersonalRepository>();
builder.Services.AddScoped<IPersonalServices, PersonalServices>(); 
builder.Services.AddScoped<IReviewRepository, ReviewRepository>(); 
builder.Services.AddScoped<IReviewServices, ReviewServices>(); 

builder.Services.AddScoped<IInfoRepository, InfoRepository>();
builder.Services.AddScoped<IInfoServices, InfoServices>(); 

builder.Services.AddCors(options =>
{
    options.AddPolicy("Frontend", policy =>
    {
        policy.AllowAnyOrigin()
        .AllowAnyHeader()
        .AllowAnyMethod(); 
    });
});


var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseCors("Frontend"); 

app.UseAuthorization();

app.MapControllers();

app.Run();
