using Flashcore.Core.Dtos;
using Flashcore.Core.Entities;
using Flashcore.Core.Interfaces;

namespace Flashcore.Core.Services;

public class CardStudyService
{
    private readonly IRepository<UserCardProgress> _progressRepository;
    private readonly IRepository<FlashCard> _cardRepository;
    private readonly Sm2Service _sm2Service;

    public CardStudyService(
        IRepository<UserCardProgress> progressRepository,
        IRepository<FlashCard> cardRepository,
        Sm2Service sm2Service)
    {
        _progressRepository = progressRepository;
        _cardRepository = cardRepository;
        _sm2Service = sm2Service;
    }

    public async Task<bool> ProcessCardAnswerAsync(int userId, int cardId, bool isKnown, double timeSpent)
    {
        if (await _cardRepository.GetByIdAsync(cardId) == null)
        {
            return false;
        }

        var progress = await _progressRepository.GetAsync(
            p => p.AppUserId == userId && p.FlashCardId == cardId);
        var isNew = progress == null;

        progress ??= new UserCardProgress
        {
            AppUserId = userId,
            FlashCardId = cardId
        };

        _sm2Service.CalculateNextReview(progress, isKnown, timeSpent);

        if (isNew)
        {
            await _progressRepository.AddAsync(progress);
        }
        else
        {
            _progressRepository.Update(progress);
        }

        await _progressRepository.SaveAsync();
        return true;
    }

    public async Task<List<CardStudyDto>> GetNextReviewCardsAsync(
        int userId,
        int? examId = null,
        int? lessonId = null,
        int? topicId = null)
    {
        var cards = await _cardRepository.GetAllWithIncludesAsync(
            card => (!examId.HasValue || card.FlashCardExams.Any(link => link.ExamId == examId.Value))
                && (!topicId.HasValue || card.TopicId == topicId.Value)
                && (!lessonId.HasValue || card.Topic.LessonId == lessonId.Value),
            card => card.Topic,
            card => card.FlashCardExams);

        var cardIds = cards.Select(card => card.Id).ToList();
        if (cardIds.Count == 0)
        {
            return [];
        }

        var progressByCardId = (await _progressRepository.GetAllAsync(
                progress => progress.AppUserId == userId && cardIds.Contains(progress.FlashCardId)))
            .ToDictionary(progress => progress.FlashCardId);
        var now = DateTime.UtcNow;

        return cards
            .Where(card => !progressByCardId.TryGetValue(card.Id, out var progress)
                || progress.NextReviewDate <= now)
            .Select(card => new CardStudyDto
            {
                Id = card.Id,
                FrontContent = card.FrontContent,
                BackContent = card.BackContent,
                CardType = (int)card.Type,
                TopicName = card.Topic.Name
            })
            .ToList();
    }
}