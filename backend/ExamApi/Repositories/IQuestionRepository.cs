using ExamApi.Models;

namespace ExamApi.Repositories;

public interface IQuestionRepository
{
    Task<Question> AddAsync(Question question, CancellationToken cancellationToken = default);
    Task<List<Question>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<Question?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task UpdateAsync(Question question, CancellationToken cancellationToken = default);
}
