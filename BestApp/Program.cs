using Microsoft.EntityFrameworkCore;
using BestApp.Controllers;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.


// ������������ DbContext � SQL Server �����������
builder.Services.AddDbContext<BestApp.Data.RemontNewContext>(options =>
    options.UseSqlServer("Server=.\\SQLEXPRESS;Database=RemontNEW;Trusted_Connection=true;TrustServerCertificate=True;"));

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.MapTechEndpoints();

app.MapUserEndpoints();

app.MapRequestEndpoints();

app.MapTechTypeEndpoints();

app.Run();
