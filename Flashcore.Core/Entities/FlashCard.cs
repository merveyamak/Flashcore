using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Text;

namespace Flashcore.Core.Entities;

public class FlashCard : BaseEntity
{
    // Kartın ön yüzü (Zengin metin ve görsel barındırabilir)
    public string FrontContent { get; set; } = string.Empty;

    // Kartın arka yüzü (Cevap veya detaylı not kısmı)
    public string? BackContent { get; set; }

    // Kartın türü (Not / Soru-Cevap)
    public CardType Type { get; set; }

    // İlişkiler: Her kart mutlaka bir konuya (Topic) bağlıdır
    public int TopicId { get; set; }
    public virtual Topic Topic { get; set; } = null!;

    // İlişkiler: Bir kart birçok sınavda yer alabilir (N-N)
    public virtual ICollection<FlashCardExam> FlashCardExams { get; set; } = new List<FlashCardExam>();
}


/// <summary>
/// Kartın türünü belirleyen Enum yapısı.
/// </summary>
public enum CardType
{
    Note = 1,        // Sadece bilgi notu
    QuestionAnswer = 2 // Çevrilebilir soru-cevap kartı
}