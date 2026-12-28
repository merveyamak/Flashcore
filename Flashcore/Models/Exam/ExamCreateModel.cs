using System.ComponentModel.DataAnnotations;

namespace Flashcore.Models.Exam;

public class ExamCreateModel
{
    [Required(ErrorMessage = "Sınav adı boş bırakılamaz.")]
    [Display(Name = "Sınav Adı")]
    public string Name { get; set; } = string.Empty;

    [Display(Name = "Açıklama")]
    public string? Description { get; set; }
}
