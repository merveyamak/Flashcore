using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Flashcore.Models.Lesson;

public class LessonEditModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Ders adı zorunludur.")]
    [Display(Name = "Ders Adı")]
    public string Name { get; set; } = string.Empty;

    // YENİ: Düzenleme ekranında seçilen sınavlar
    [Required(ErrorMessage = "Lütfen en az bir sınav seçin.")]
    [Display(Name = "Bağlı Olduğu Sınavlar")]
    public List<int> SelectedExamIds { get; set; } = new List<int>();

    public List<SelectListItem>? ExamList { get; set; }
}