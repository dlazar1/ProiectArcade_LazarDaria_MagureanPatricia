using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using ProiectArcade_LazarDaria_MagureanPatricia.Data;
using Microsoft.AspNetCore.Identity;
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddDbContext<ProiectArcade_LazarDaria_MagureanPatriciaContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("ProiectArcade_LazarDaria_MagureanPatriciaContext") ?? throw new InvalidOperationException("Connection string 'ProiectArcade_LazarDaria_MagureanPatriciaContext' not found.")));

builder.Services.AddDefaultIdentity<IdentityUser>(options => {
    options.SignIn.RequireConfirmedAccount = false; 
})
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<ProiectArcade_LazarDaria_MagureanPatriciaContext>();

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("AdminOnly", policy =>
        policy.RequireRole("Admin"));
});

builder.Services.AddRazorPages(options =>
{
    options.Conventions.AuthorizeFolder("/Activities");
    options.Conventions.AuthorizeFolder("/Resources");

    options.Conventions.AllowAnonymousToPage("/Activities/Index");
    options.Conventions.AllowAnonymousToPage("/Activities/Details");

    options.Conventions.AllowAnonymousToPage("/Resources/Index");
    options.Conventions.AllowAnonymousToPage("/Resources/Details");

    options.Conventions.AuthorizeFolder("/Reservations");

    
});



var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
}
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();

app.UseAuthorization();

app.MapRazorPages();

app.Run();
