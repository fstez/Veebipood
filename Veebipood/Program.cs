using Microsoft.EntityFrameworkCore;
using Veebipood.Data;

var builder = WebApplication.CreateBuilder(args);

// CORS (добавь до Build)
builder.Services.AddCors(opts =>
{
    opts.AddPolicy("Dev", p => p
        .WithOrigins("http://localhost:3000")   // CRA
        .AllowAnyHeader()
        .AllowAnyMethod());
});

builder.Services.AddDbContext<ApplicationDbContext>(opts =>
    opts.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddControllers().AddJsonOptions(o =>
{
    o.JsonSerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
    o.JsonSerializerOptions.WriteIndented = true;
});

builder.Services.AddHttpClient("photos", c =>
{
    c.BaseAddress = new Uri("https://jsonplaceholder.typicode.com/");
});

builder.Services.AddEndpointsApiExplorer();


var app = builder.Build();


app.UseHttpsRedirection();        // можно оставить
app.UseCors("Dev");               // <-- ВКЛЮЧИ CORS

app.MapControllers();
app.Run();
