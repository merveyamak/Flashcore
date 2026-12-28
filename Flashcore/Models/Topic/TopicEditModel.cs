using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Flashcore.Models.Topic;

public class TopicEditModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Konu adı zorunludur.")]
    [Display(Name = "Konu Adı")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Lütfen bir ders seçin.")]
    [Display(Name = "Ait Olduğu Ders")]
    public int LessonId { get; set; }

    public List<SelectListItem>? LessonList { get; set; }
}