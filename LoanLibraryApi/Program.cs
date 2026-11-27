using LoaanLibrary;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddDbContext<LoanBookContext>(s => s.UseSqlServer(@"Server=(localdb)\mssqllocaldb;Database=LoanBookDb;trusted_connection=True;TrustServerCertificate=True;"));



var app = builder.Build();

// Configure the HTTP request pipeline.


app.MapControllers();

app.Run();
