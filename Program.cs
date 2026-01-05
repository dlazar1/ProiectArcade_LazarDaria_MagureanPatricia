using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using ProiectArcade_LazarDaria_MagureanPatricia.Data;
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages();
builder.Services.AddDbContext<ProiectArcade_LazarDaria_MagureanPatriciaContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("ProiectArcade_LazarDaria_MagureanPatriciaContext") ?? throw new InvalidOperationException("Connection string 'ProiectArcade_LazarDaria_MagureanPatriciaContext' not found.")));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
}
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapRazorPages();

app.Run();
