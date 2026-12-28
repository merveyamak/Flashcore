using System.Collections.Generic;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Flashcore.Core.Entities;

public class Lesson : BaseEntity
{
    public string Name { get; set; } = string.Empty;

    //Bir ders birden fazla sınava bağlı olabilir(Many-to-Many)
    public virtual ICollection<Exam> Exams { get; set; } = new List<Exam>();

    // İlişki: Bir dersin altında birçok konu (Topic) bulunur.
    // 'virtual' kelimesi Entity Framework'ün bu veriyi daha kolay çekmesini sağlar.
    public virtual ICollection<Topic> Topics { get; set; } = new List<Topic>();
}
