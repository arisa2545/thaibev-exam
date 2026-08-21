using ExamApi.Data;
using ExamApi.Models;

namespace ExamApi.Repositories;

public class QuestionRepository(AppDbContext db) : IQuestionRepository
{
    public async Task<Question> AddAsync(Question question, CancellationToken cancellationToken = default)
    {
        db.Questions.Add(question);
        await db.SaveChangesAsync(cancellationToken);
        return question;
    }
}
