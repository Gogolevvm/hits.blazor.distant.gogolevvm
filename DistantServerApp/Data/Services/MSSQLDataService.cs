using Microsoft.EntityFrameworkCore;
using DistantServerApp.Data.Interfaces;

namespace DistantServerApp.Data.Services
{
    public class MSSQLDataService(ApplicationDbContext context) : IDataService
    {
        public async Task<IEnumerable<Course>> GetCoursesAsync()
        {
            return await context.Courses.ToListAsync();
        }

        public async Task<Course> GetCourseAsync(int id)
        {
            return await context.Courses.FirstAsync(x => x.Id == id);
        }

        public async Task SaveCourseAsync(Course course)
        {
            if (course.Id == 0)
            {
                await context.Courses.AddAsync(course);
            }
            else
            {
                context.Courses.Update(course);
            }
            await context.SaveChangesAsync();
        }
        public async Task DeleteCourseAsync(int id)
        {
            var course = await context.Courses.FirstAsync(x => x.Id == id);
            context.Courses.Remove(course);
            await context.SaveChangesAsync();
        }

        public async Task<IEnumerable<Lesson>> GetLessonsAsync()
        {
            return await context.Lessons.ToListAsync();
        }

        public async Task<IEnumerable<Lesson>> GetLessonsByCourseAsync(int courseId)
        {
            return await context.Lessons.Where(x => x.CourseId == courseId).ToListAsync();
        }

        public async Task SaveLessonAsync(Lesson lesson)
        {
            if (lesson.Id == 0)
            {
                await context.Lessons.AddAsync(lesson);
            }
            else
            {
                context.Lessons.Update(lesson);
            }
            await context.SaveChangesAsync();
        }
        public async Task<Lesson> GetLessonAsync(int id)
        {
            return await context.Lessons.FirstAsync(x => x.Id == id);
        }
        public async Task SaveStudentTaskAsync(StudentTask task)
        {
            await context.StudentTasks.AddAsync(task);
            await context.SaveChangesAsync();
        }

        public async Task<IEnumerable<StudentTask>> GetTasksByLessonAsync(int lessonId)
        {
            return await context.StudentTasks.Where(t => t.LessonId == lessonId).ToListAsync();
        }

        public async Task GradeTaskAsync(int taskId, int grade)
        {
            var task = await context.StudentTasks.FirstAsync(t => t.Id == taskId);
            task.Grade = grade;
            await context.SaveChangesAsync();
        }

        public async Task<IEnumerable<Question>> GetQuestionsByLessonAsync(int lessonId)
        {
            return await context.Questions
                .Where(q => q.LessonId == lessonId)
                .ToListAsync();
        }

        public async Task SaveQuestionAsync(Question question)
        {
            await context.Questions.AddAsync(question);
            await context.SaveChangesAsync();
        }
    }
}
