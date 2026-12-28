
namespace Flashcore.Core.Entities;

public class Topic : BaseEntity
{
    public string Name { get; set; } = string.Empty;

    // Hangi derse ait olduğunu belirtmek için yabancı anahtar (Foreign Key)
    public int LessonId { get; set; }

    // İlişki: Bu konunun hangi derse ait olduğunu tutan nesne
    public virtual Lesson Lesson { get; set; } = null!;
}
