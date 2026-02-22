using _02_razor.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages();

var cadena = builder.Configuration.GetConnectionString("MiConexion")
    ?? throw new Exception("No hay cadena de conexión");

builder.Services.AddDbContext<MiContexto>(options =>
    options.UseSqlServer(cadena));

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();
app.UseAuthorization();

app.MapRazorPages();

app.Run();
