using CourseAPI.Models;
using CourseAPI.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();


// Data Seeding:
// Data seeding means adding default data to the database automatically
// when the application starts for the first time.
// It is useful for testing and initializing the database with sample data.

//Then the seeding code:

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

    if (!db.Courses.Any())
    {
        db.Courses.AddRange(
            new Course
            {
                Name = "C#",
                Duration = 30,
                Instructor = "Ali"
            },
            new Course
            {
                Name = "ASP.NET",
                Duration = 40,
                Instructor = "Ahmed"
            });

        db.SaveChanges();
    }
}