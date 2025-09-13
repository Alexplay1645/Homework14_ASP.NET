using Microsoft.EntityFrameworkCore;
using Homework14_ASP.NET.Data;
using Homework14_ASP.NET.Filters;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddScoped<TimestampFilter>();
builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseInMemoryDatabase("TodoDb"));

var app = builder.Build();

app.UseStaticFiles();
app.MapDefaultControllerRoute();
app.Run();
