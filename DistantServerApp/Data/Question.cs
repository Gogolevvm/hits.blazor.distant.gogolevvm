using System.ComponentModel.DataAnnotations;

namespace DistantServerApp.Data
{
    public class Question
    {
        public int Id { get; set; }

        public int LessonId { get; set; }
        public Lesson? Lesson { get; set; }

        [Required]
        public string Text { get; set; } = string.Empty;

        [Required]
        public string OptionA { get; set; } = string.Empty;

        [Required]
        public string OptionB { get; set; } = string.Empty;

        [Required]
        public string OptionC { get; set; } = string.Empty;

        [Required]
        public string OptionD { get; set; } = string.Empty;

        
        [Required]
        public string CorrectAnswer { get; set; } = "A";
    }
}