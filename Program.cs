using Microsoft.Data.SqlClient;
using System.Data;
using UrlShortenerNotion.Repositories;
using UrlShortenerNotion.Services;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// DI registrations
builder.Services.AddSingleton<IUrlRepository, InMemoryUrlRepository>(); // persist for app lifetime since we are using in-memory list // P1
//builder.Services.AddScoped<IUrlRepository, SqlUrlRepository> (); //persistance db, hence we are using Scoped registration.              // P2
builder.Services.AddScoped<IUrlService, UrlService>();

builder.Services.AddScoped<IDbConnection>(sp =>
    new SqlConnection(builder.Configuration.GetConnectionString("DefaultConnection"))); // to get ready to use Sql Connection wherever needed

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.MapControllers();
app.Run();
