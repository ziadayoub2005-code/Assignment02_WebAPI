using BanhaTask02.Entities;
using Microsoft.EntityFrameworkCore;

namespace BanhaTask02.Data.DbContexts
{
    public class AppDbContext : DbContext
    {
        public DbSet<Department> Departments { get; set; }
        public DbSet<Course> Courses { get; set; }

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Department>()
                .HasMany(d => d.Courses)
                .WithOne(c => c.Department)
                .HasForeignKey(c => c.DeptId);

            modelBuilder.Entity<Department>().HasData(
                new Department { stID = 1, Name = "Computer Science" },
                new Department { stID = 2, Name = "Information Systems" },
                new Department { stID = 3, Name = "Software Engineering" }
            );

            modelBuilder.Entity<Course>().HasData(
                new Course { Id = 1, Name = "Data Structures", Description = "Core data structures and complexity", Duration = 40, DeptId = 1 },
                new Course { Id = 2, Name = "Algorithms", Description = "Design and analysis of algorithms", Duration = 45, DeptId = 1 },
                new Course { Id = 3, Name = "Operating Systems", Description = "Processes, threads, and memory management", Duration = 50, DeptId = 1 },
                new Course { Id = 4, Name = "Database Systems", Description = "Relational design and SQL", Duration = 36, DeptId = 2 },
                new Course { Id = 5, Name = "System Analysis", Description = "Requirements and UML modeling", Duration = 30, DeptId = 2 },
                new Course { Id = 6, Name = "ASP.NET Core Web API", Description = "Building RESTful APIs with .NET 8", Duration = 48, DeptId = 3 }
            );
        }
    }
}
