using ExamApi.DTOs;
using ExamApi.Exceptions;
using ExamApi.Models;
using ExamApi.Repositories;

namespace ExamApi.Services;

public class QuestionService(IQuestionRepository repository) : IQuestionService
{
    private const int MinChoiceCount = 2;

    public async Task<int> CreateAsync(CreateQuestionRequest request, CancellationToken cancellationToken = default)
    {
        var questionText = request.QuestionText?.Trim() ?? string.Empty;

        if (string.IsNullOrEmpty(questionText))
        {
            throw new ValidationException("กรุณากรอกคำถาม");
        }

        // choice ที่เว้นว่างถูกกรองทิ้ง ไม่ถือเป็น error
        var choiceTexts = (request.Choices ?? [])
            .Where(text => !string.IsNullOrWhiteSpace(text))
            .Select(text => text.Trim())
            .ToList();

        if (choiceTexts.Count < MinChoiceCount)
        {
            throw new ValidationException($"กรุณากรอกคำตอบอย่างน้อย {MinChoiceCount} ข้อ");
        }

        var question = new Question
        {
            QuestionText = questionText,
            CreatedDate = DateTime.Now,
            Choices = choiceTexts
                .Select((text, index) => new Choice
                {
                    ChoiceNo = index + 1,
                    ChoiceText = text
                })
                .ToList()
        };

        await repository.AddAsync(question, cancellationToken);

        return question.Id;
    }

    public async Task<List<QuestionDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var questions = await repository.GetAllAsync(cancellationToken);

        return questions.Select(q => new QuestionDto
        {
            Id = q.Id,
            QuestionText = q.QuestionText,
            Choices = q.Choices
                .Select(c => new ChoiceDto { ChoiceNo = c.ChoiceNo, ChoiceText = c.ChoiceText })
                .ToList()
        })
        .ToList();

    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var question = await repository.GetByIdAsync(id, cancellationToken) ?? throw new NotFoundException($"ไม่พบข้อสอบที่ต้องการลบ (Id: {id})");

        question.IsDeleted = true;
        question.UpdatedDate = DateTime.Now;

        await repository.UpdateAsync(question, cancellationToken);
    }
}
