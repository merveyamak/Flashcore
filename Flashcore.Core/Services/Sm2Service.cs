using Flashcore.Core.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Flashcore.Core.Services;

public class Sm2Service
{
    public void CalculateNextReview(UserCardProgress progress, bool isKnown, double timeSpent)
    {
        int quality;

        // 1. ADIM: Süreye ve Bilme Durumuna Göre Kalite Puanı (q: 0-5 arası) Hesaplama
        if (!isKnown)
        {
            quality = 0; // Bilmiyorsa doğrudan 0 puan
        }
        else
        {
            // Biliyorsa cevaplama hızına göre puan veriyoruz
            if (timeSpent <= 3) quality = 5;      // Çok hızlı ve emin (3 saniyeden az)
            else if (timeSpent <= 7) quality = 4; // Normal hızda doğru cevap (3-7 saniye)
            else quality = 3;                     // Hatırlamakta zorlandı (7 saniyeden fazla)
        }

        // 2. ADIM: SM-2 Matematiğini Uygulama
        if (quality < 3)
        {
            // Kullanıcı kartı bilemediyse seriyi sıfırla ve yarın tekrar göster
            progress.Repetition = 0;
            progress.Interval = 1;
        }
        else
        {
            // Kullanıcı kartı bildiyse tekrar aralığını uzat
            if (progress.Repetition == 0)
            {
                progress.Interval = 1; // 1. Doğru: 1 gün sonra
            }
            else if (progress.Repetition == 1)
            {
                progress.Interval = 6; // 2. Doğru: 6 gün sonra
            }
            else
            {
                // sonraki doğrular: Önceki aralık * Kolaylık Faktörü
                progress.Interval = (int)Math.Round(progress.Interval * progress.EaseFactor);
            }

            progress.Repetition++;

            // Kolaylık faktörünü (EaseFactor) güncelleme formülü
            progress.EaseFactor = progress.EaseFactor + (0.1 - (5 - quality) * (0.08 + (5 - quality) * 0.02));
        }

        // Güvenlik sınırı: EaseFactor asla 1.3'ün altına düşmemeli
        if (progress.EaseFactor < 1.3) progress.EaseFactor = 1.3;

        // 3. ADIM: İstatistik ve Tarih Güncelleme
        progress.TimesReviewed++;
        progress.NextReviewDate = DateTime.UtcNow.AddDays(progress.Interval);
    }
}