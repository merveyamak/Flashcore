namespace Flashcore.Models.Topic;

public class TopicViewModel
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string LessonName { get; set; } = string.Empty; // Hangi derse ait olduğunu görmek için
    public string ExamName { get; set; } = string.Empty;   // Hangi sınava ait olduğunu görmek için (Opsiyonel ama şık)
}