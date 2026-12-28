using System;
using System.Collections.Generic;
using System.Text;

namespace Flashcore.Core.Entities;

public class UserCardProgress : BaseEntity
{
    // 1. KULLANICI İLİŞKİSİ
    // AppUser sınıfı IdentityUser<int> olduğu için UserId tipi 'int' olmalıdır.
    public int AppUserId { get; set; }
    public virtual AppUser AppUser { get; set; } = null!;

    // 2. KART İLİŞKİSİ
    public int FlashCardId { get; set; }
    public virtual FlashCard FlashCard { get; set; } = null!;

    // 3. SM-2 ALGORİTMA PARAMETRELERİ

    // Kartın hatırlanma kolaylığı çarpanı (Başlangıç değeri: 2.5)
    public double EaseFactor { get; set; } = 2.5;

    // Bir sonraki tekrarın kaç gün sonra olacağı (0: Bugün/Hemen)
    public int Interval { get; set; } = 0;

    // Kartın üst üste kaç kez doğru bilindiği serisi
    public int Repetition { get; set; } = 0;

    // Algoritmanın hesapladığı tam tekrar tarihi ve saati
    public DateTime NextReviewDate { get; set; } = DateTime.UtcNow;

    // 4. İSTATİSTİKSEL ALAN (İleride "En çok zorlandığın kartlar" raporu için çok işe yarayacak)
    public int TimesReviewed { get; set; } = 0;
}