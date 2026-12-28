using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Flashcore.Models.Lesson;

public class LessonCreateModel
{
    [Required(ErrorMessage = "Ders adı zorunludur.")]
    [Display(Name = "Ders Adı")]
    public string Name { get; set; } = string.Empty;

    // Seçilen birden fazla sınavın ID'lerini tutacak liste
    [Required(ErrorMessage = "Lütfen en az bir sınav seçin.")]
    [Display(Name = "Bağlı Olduğu Sınavlar")]
    public List<int> SelectedExamIds { get; set; } = new List<int>();

    // Checkbox veya Multi-select listesi için sınav havuzu
    public List<SelectListItem>? ExamList { get; set; }
}