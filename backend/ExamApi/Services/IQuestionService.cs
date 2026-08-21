using ExamApi.DTOs;

namespace ExamApi.Services; 

public interface IQuestionService
{
    Task<int> CreateAsync(CreateQuestionRequest question, CancellationToken cancellationToken = default);
    Task<List<QuestionDto>> GetAllAsync(CancellationToken cancellationToken = default);
    Task DeleteAsync(int id, CancellationToken cancellationToken = default);
}
