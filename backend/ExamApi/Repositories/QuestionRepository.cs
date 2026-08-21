using ExamApi.Data;
using ExamApi.Models;
using Microsoft.EntityFrameworkCore;

namespace ExamApi.Repositories;

public class QuestionRepository(AppDbContext db) : IQuestionRepository
{
    public async Task<Question> AddAsync(Question question, CancellationToken cancellationToken = default)
    {
        db.Questions.Add(question);
        await db.SaveChangesAsync(cancellationToken);
        return question;
    }

    public async Task<List<Question>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await db.Questions
            .AsNoTracking()
            .Include(q => q.Choices.OrderBy(c => c.ChoiceNo))
            .OrderBy(q => q.Id)
            .ToListAsync(cancellationToken);
    }

    public async Task<Question?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await db.Questions.FirstOrDefaultAsync(q => q.Id == id, cancellationToken);
    }

    public async Task UpdateAsync(Question question, CancellationToken cancellationToken = default)
    {
        db.Questions.Update(question);
        await db.SaveChangesAsync(cancellationToken);
    }
}
