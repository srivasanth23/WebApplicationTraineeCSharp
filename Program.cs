using Microsoft.EntityFrameworkCore;
using WebApplicationTrainee.Models;

var builder = WebApplication.CreateBuilder(args); // it initiate the application

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<TraineeContext>( opt => opt.UseSqlServer());
builder.Services.AddMvc();

var app = builder.Build(); // returns the fully configured application

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

// Configuring the route // this is default route for home controller
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
