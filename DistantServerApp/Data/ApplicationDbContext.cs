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

        public DbSet<Question> Questions { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<Course>().HasData(
                new Course { Id = 1, Title = "Введение в программирование", Description = "Основы C# и алгоритмов" },
                new Course { Id = 2, Title = "Веб-разработка на Blazor", Description = "Создание интерактивных интерфейсов" },
                new Course { Id = 3, Title = "Базы данных", Description = "Проектирование и SQL-запросы" }
            );

            builder.Entity<Lesson>().HasData(
     new Lesson { Id = 1, CourseId = 2, Title = "Настройка среды разработки", Content = "Видео-лекция 1", VideoUrl = "lecture1.mp4" },
     new Lesson { Id = 2, CourseId = 2, Title = "Создаем первое приложение Blazor", Content = "Видео-лекция 2", VideoUrl = "lecture2.mp4" },
     new Lesson { Id = 3, CourseId = 2, Title = "Создаем данные в приложении", Content = "Видео-лекция 3", VideoUrl = "lecture3.mp4" }
 );
            builder.Entity<Question>().HasData(
    new Question
    {
        Id = 1,
        LessonId = 1,
        Text = "Какой проект создается для разработки Web-приложения в платформе Blazor?",
        OptionA = "Blazor Web App",
        OptionB = "Console App",
        OptionC = "Class Library",
        OptionD = "WPF App",
        CorrectAnswer = "A"
    },
    new Question
    {
        Id = 2,
        LessonId = 1,
        Text = "На каком редакторе можно создать Web-приложение в Blazor?",
        OptionA = "Только Visual Studio",
        OptionB = "Только Visual Studio Code",
        OptionC = "Visual Studio и Visual Studio Code",
        OptionD = "Только Notepad",
        CorrectAnswer = "C"
    },
    new Question
    {
        Id = 3,
        LessonId = 1,
        Text = "Какой тип файла создается для создания страницы?",
        OptionA = ".cs",
        OptionB = ".html",
        OptionC = ".razor",
        OptionD = ".xaml",
        CorrectAnswer = "C"
    }
);
        }
    }
}