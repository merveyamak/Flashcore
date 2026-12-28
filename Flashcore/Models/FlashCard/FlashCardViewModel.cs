using Flashcore.Core.Entities;

namespace Flashcore.Models.FlashCard;

public class FlashCardViewModel
{
    public int Id { get; set; }
    public string FrontContentPreview { get; set; } = string.Empty; // HTML etiketlerinden arındırılmış kısa ön izleme
    public CardType Type { get; set; }
    public string TopicName { get; set; } = string.Empty;
    public string ConnectedExams { get; set; } = string.Empty; // "TYT, KPSS" gibi yan yana yazdırmak için
}