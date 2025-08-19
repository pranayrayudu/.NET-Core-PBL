using UrlShortenerNotion.Repositories;
using UrlShortenerNotion.Services;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// DI registrations
builder.Services.AddScoped<IUrlService, UrlService>();
builder.Services.AddSingleton<IUrlRepository, InMemoryUrlRepository>(); // persist for app lifetime since we are using in-memory list

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.MapControllers();
app.Run();
