using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace DistantServerApp.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Course> Courses { get; set; }
        public DbSet<Lesson> Lessons { get; set; }
        public DbSet<StudentTask> StudentTasks { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<Course>().HasData(
                new Course { Id = 1, Title = "Введение в программирование", Description = "Основы C# и алгоритмов" },
                new Course { Id = 2, Title = "Веб-разработка на Blazor", Description = "Создание интерактивных интерфейсов" },
                new Course { Id = 3, Title = "Базы данных", Description = "Проектирование и SQL-запросы" }
            );

            builder.Entity<Lesson>().HasData(
                new Lesson { Id = 1, CourseId = 1, Title = "Переменные и типы данных", Content = "Видео-лекция 1" },
                new Lesson { Id = 2, CourseId = 1, Title = "Циклы и условия", Content = "Видео-лекция 2" },
                new Lesson { Id = 3, CourseId = 2, Title = "Компоненты Blazor", Content = "Видео-лекция 3" }
            );
        }
    }
}