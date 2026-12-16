namespace DistantServerApp.Data.Interfaces
{
    public interface IDataService
    {
        Task<IEnumerable<Course>> GetCoursesAsync();
        Task<Course> GetCourseAsync(int id);
        Task SaveCourseAsync(Course course);
        Task DeleteCourseAsync(int id);


        Task<IEnumerable<Lesson>> GetLessonsAsync();
        Task<IEnumerable<Lesson>> GetLessonsByCourseAsync(int courseId);
        Task<Lesson> GetLessonAsync(int id);
        Task SaveLessonAsync(Lesson lesson);


        Task SaveStudentTaskAsync(StudentTask task);
        Task<IEnumerable<StudentTask>> GetTasksByLessonAsync(int lessonId);
        Task GradeTaskAsync(int taskId, int grade);
        Task<IEnumerable<Question>> GetQuestionsByLessonAsync(int lessonId);

        Task SaveQuestionAsync(Question question);
    }
}
