namespace Flashcore.Core.Entities;

//Bu tablo, her kullanıcının hangi kartla ne kadar süredir haşır
//neşir olduğunu ve Spaced Repetition (Aralıklı Tekrar) algoritmasının durumunu tutacak.
public class FlashCardProgress : BaseEntity
{
    public int FlashCardId { get; set; }
    public virtual FlashCard FlashCard { get; set; } = null!;

    // IdentityUser<int> kullandığımız için UserId tipini int yapıyoruz
    public int UserId { get; set; }

    // --- Algoritma Verileri ---

    // Kartın kullanıcıya tekrar gösterileceği hedef tarih
    public DateTime NextReviewDate { get; set; } = DateTime.UtcNow;

    // Kartın iki gösterimi arasındaki gün sayısı (Aralık)
    public int IntervalDays { get; set; } = 0;

    // Kartın zorluk derecesini belirleyen kolaylık çarpanı (Ease Factor)
    // Başlangıç değeri standart olarak 2.5'tir.
    public double EaseFactor { get; set; } = 2.5;

    // Kullanıcının bu kartı üst üste kaç kez doğru bildiğinin sayısı
    public int Repetitions { get; set; } = 0;

    // Analizler için son çalışma tarihi
    public DateTime? LastReviewedAt { get; set; }
}