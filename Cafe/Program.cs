using Cafe.DAL;
using Cafe.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

    

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<AppDbContext>(ops =>
    ops.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")
        )
    );

builder.Services.AddIdentity<AppUser, IdentityRole>(ops =>
{
    ops.Password.RequireNonAlphanumeric = true;
    ops.Password.RequiredLength = 8;
    ops.Lockout.AllowedForNewUsers = true;
    ops.Lockout.MaxFailedAccessAttempts = 5;
    ops.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(3);
}).AddEntityFrameworkStores<AppDbContext>().AddDefaultTokenProviders();

var app = builder.Build();


app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();


app.UseAuthentication();
app.UseAuthorization();



app.MapControllerRoute(
            name: "admin",
            pattern: "{area:exists}/{controller=Chef}/{action=Index}/{id?}"
          );

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
