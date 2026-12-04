using Microsoft.EntityFrameworkCore;
using PersonalProfileApp.Models;

namespace PersonalProfileApp.Data;

public sealed class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
    : DbContext(options)
{
    public DbSet<Student> Students => Set<Student>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Student>().HasData(
            new Student { Id = 1, FirstName = "Aigerim", LastName = "Sarsen", Specialty = "Computer Science", ProfileImagePath = null },
            new Student { Id = 2, FirstName = "Dias", LastName = "Nurlan", Specialty = "Software Engineering", ProfileImagePath = null },
            new Student { Id = 3, FirstName = "Madina", LastName = "Omarova", Specialty = "Information Systems", ProfileImagePath = null },
            new Student { Id = 4, FirstName = "Alikhan", LastName = "Bekov", Specialty = "Cybersecurity", ProfileImagePath = null },
            new Student { Id = 5, FirstName = "Dana", LastName = "Kassym", Specialty = "Data Science", ProfileImagePath = null },
            new Student { Id = 6, FirstName = "Arman", LastName = "Tulegen", Specialty = "Computer Science", ProfileImagePath = null },
            new Student { Id = 7, FirstName = "Aruzhan", LastName = "Murat", Specialty = "Software Engineering", ProfileImagePath = null },
            new Student { Id = 8, FirstName = "Nursultan", LastName = "Aliyev", Specialty = "Information Systems", ProfileImagePath = null },
            new Student { Id = 9, FirstName = "Kamila", LastName = "Ilyas", Specialty = "Cybersecurity", ProfileImagePath = null },
            new Student { Id = 10, FirstName = "Erlan", LastName = "Zhaksy", Specialty = "Data Science", ProfileImagePath = null },
            new Student { Id = 11, FirstName = "Amina", LastName = "Serik", Specialty = "Computer Science", ProfileImagePath = null },
            new Student { Id = 12, FirstName = "Miras", LastName = "Adil", Specialty = "Software Engineering", ProfileImagePath = null });
    }
}
