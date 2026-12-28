namespace Flashcore.Models.Lesson;

public class LessonViewModel
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string ExamName { get; set; } = string.Empty; // Dersin hangi sınava ait olduğunu kullanıcı görsün
}