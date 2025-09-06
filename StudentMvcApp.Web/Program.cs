using Microsoft.EntityFrameworkCore;
using StudentMvcApp.Data.Models;  // Add the namespace for DbContext
using StudentMvcApp.Services;
using StudentMvcApp.Entities.DTOs;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// Register the DbContext with SQLite
builder.Services.AddDbContext<StudentDbContext>(options =>
    options.UseSqlite("Data Source=../students.db"));  // Adjust path as needed

// Register the Service Layer
builder.Services.AddScoped<IStudentService, StudentService>();  // Register IStudentService and its implementation

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Students}/{action=Index}/{id?}");

app.Run();
