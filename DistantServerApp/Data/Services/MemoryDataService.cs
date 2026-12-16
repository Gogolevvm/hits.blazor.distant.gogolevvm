using DistantServerApp.Data.Interfaces;

namespace DistantServerApp.Data.Services
{
    public class MemoryDataService : IDataService
    {
        private static IEnumerable<Course> cources {  get; } =
        [
            new () { Id=1, Title = "Курс C#", Description = "Описание курса" },
         new () { Id=2, Title = "Курс ООП", Description = "Описание курса" },
          new () { Id=3, Title = "Курс Blazor", Description = "Описание курса" },
        ];

        public Task DeleteCourseAsync(int id)
        {
            throw new NotImplementedException();
        }

        public Task<Course> GetCourseAsync(int id)
        {
            throw new NotImplementedException();
        }

        public async Task<IEnumerable<Course>> GetCoursesAsync()
        {
            await Task.Delay(1000);
            return await Task.FromResult(cources);
        }

        public Task<Lesson> GetLessonAsync(int id)
        {
            throw new NotImplementedException();
        }

        public Task<IEnumerable<Lesson>> GetLessonsAsync()
        {
            throw new NotImplementedException();
        }

        public Task<IEnumerable<Lesson>> GetLessonsByCourseAsync(int courseId)
        {
            throw new NotImplementedException();
        }

        public Task<IEnumerable<Question>> GetQuestionsByLessonAsync(int lessonId)
        {
            throw new NotImplementedException();
        }

        public Task<IEnumerable<StudentTask>> GetTasksByLessonAsync(int lessonId)
        {
            throw new NotImplementedException();
        }

        public Task GradeTaskAsync(int taskId, int grade)
        {
            throw new NotImplementedException();
        }

        public Task SaveCourseAsync(Course course)
        {
            throw new NotImplementedException();
        }

        public Task SaveLessonAsync(Lesson lesson)
        {
            throw new NotImplementedException();
        }

        public Task SaveQuestionAsync(Question question)
        {
            throw new NotImplementedException();
        }

        public Task SaveStudentTaskAsync(StudentTask task)
        {
            throw new NotImplementedException();
        }
    }
}
