
namespace Flashcore.Core.Entities;

public class Exam : BaseEntity 
{
    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }

    public virtual ICollection<Lesson> Lessons { get; set; } = new List<Lesson>();
}
