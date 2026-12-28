namespace Flashcore.Models.FlashCard
{
    public class FlashCardStudyViewModel
    {
        public int Id { get; set; }
        public string FrontContent { get; set; } = string.Empty;
        public string BackContent { get; set; } = string.Empty;
        public int Type { get; set; } // Soru-Cevap, D/Y vb.
        public string TopicName { get; set; } = string.Empty;
    }
}