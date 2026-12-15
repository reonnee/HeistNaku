using HeistNaku.Puzzles;
using HeistNaku.Data;
using HeistNaku.Models;
using HeistNaku.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Database configuration
var connectionString = builder.Configuration
    .GetConnectionString("DefaultConnection");

builder.Services.AddDbContext<ApplicationDbContext>(
    options => options.UseSqlServer(connectionString));

// Authentication
builder.Services.AddDefaultIdentity<ApplicationUser>(
    options =>
    {
        options.SignIn.RequireConfirmedAccount = false;
    })
    .AddEntityFrameworkStores<ApplicationDbContext>();

// MVC and Razor Pages
builder.Services.AddControllersWithViews();
builder.Services.AddRazorPages();

// GAME SERVICES — IMPORTANT
builder.Services.AddScoped<INetworkGenerator, NetworkGenerator>();
builder.Services.AddScoped<IPuzzleService, PuzzleService>();
builder.Services.AddScoped<IGameService, GameService>();

// Leaderboard service - NEW
builder.Services.AddScoped<ILeaderboardService, LeaderboardService>();

// Individual puzzle implementations

builder.Services.AddScoped<IPuzzle, MathPuzzle>();

builder.Services.AddScoped<IPuzzle, MemoryPuzzle>();

builder.Services.AddScoped<IPuzzle, OddSymbolPuzzle>();

builder.Services.AddScoped<IPuzzle, SequencePuzzle>();

var app = builder.Build();

// HTTP request pipeline
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.MapRazorPages();

app.Run();
