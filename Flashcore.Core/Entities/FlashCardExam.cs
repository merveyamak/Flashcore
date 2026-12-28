using System;
using System.Collections.Generic;
using System.Text;

namespace Flashcore.Core.Entities;

public class FlashCardExam : BaseEntity
{
    public int FlashCardId { get; set; }
    public virtual FlashCard FlashCard { get; set; } = null!;

    public int ExamId { get; set; }
    public virtual Exam Exam { get; set; } = null!;
}
