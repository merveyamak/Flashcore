namespace Flashcore.Core.Dtos;
public class CardStudyDto
{
    public int Id { get; set; }
    public string FrontContent { get; set; } = string.Empty;
    public string? BackContent { get; set; }
    public int CardType { get; set; } // Note = 1, QuestionAnswer = 2
    public string TopicName { get; set; } = string.Empty;
}