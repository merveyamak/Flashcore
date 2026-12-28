using System.ComponentModel.DataAnnotations;
using Flashcore.Core.Entities;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Flashcore.Models.FlashCard;

public class FlashCardEditModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Kartın ön yüzü boş bırakılamaz.")]
    [Display(Name = "Ön Yüz (Soru / Not Başlığı)")]
    public string FrontContent { get; set; } = string.Empty;

    [Display(Name = "Arka Yüz (Cevap / Detay Bilgi)")]
    public string? BackContent { get; set; }

    [Required(ErrorMessage = "Lütfen bir kart türü seçin.")]
    [Display(Name = "Kart Türü")]
    public CardType Type { get; set; }

    // Düzenleme Esnasında Seçili Gelecek Alanlar
    [Required(ErrorMessage = "Lütfen önce bir ders seçin.")]
    [Display(Name = "Ders")]
    public int SelectedLessonId { get; set; }
    public List<SelectListItem>? LessonList { get; set; }

    [Required(ErrorMessage = "Lütfen kartın ait olacağı konuyu seçin.")]
    [Display(Name = "Konu")]
    public int TopicId { get; set; }
    public List<SelectListItem>? TopicList { get; set; }

    // Sınav Seçimleri (Many-to-Many Checkbox)
    [Required(ErrorMessage = "Lütfen en az bir sınav seçin.")]
    [Display(Name = "Bu Kartın Gösterileceği Sınavlar")]
    public List<int> SelectedExamIds { get; set; } = new();
    public List<SelectListItem>? ExamList { get; set; }
}