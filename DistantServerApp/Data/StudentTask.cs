using System.ComponentModel.DataAnnotations;

namespace DistantServerApp.Data
{
    public class StudentTask
    {
        public int Id { get; set; }

        public int LessonId { get; set; }
        public Lesson? Lesson { get; set; }

        [Required]
        public string? StudentName { get; set; }
        [Required]
        public string? Answer { get; set; }
        public int? Grade { get; set; }
    }
}
