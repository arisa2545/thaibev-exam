using ExamApi.DTOs;

namespace ExamApi.Services; 

public interface IQuestionService
{
    Task<int> CreateAsync(CreateQuestionRequest question, CancellationToken cancellationToken = default);
}
