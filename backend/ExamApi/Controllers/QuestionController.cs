using ExamApi.DTOs;
using ExamApi.Exceptions;
using ExamApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace ExamApi.Controllers;

[ApiController]
[Route("api/questions")]
public class QuestionController(IQuestionService service) : ControllerBase
{
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult>  CreateQuestionAsync(CreateQuestionRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var id = await service.CreateAsync(request, cancellationToken);
            return StatusCode(StatusCodes.Status201Created, new { id });
        }
        catch (ValidationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }

    }

    [HttpGet]
    [ProducesResponseType<List<QuestionDto>>(StatusCodes.Status200OK)]
    public async Task<List<QuestionDto>> GetQuestionsAsync(CancellationToken cancellationToken)
    {
        return await service.GetAllAsync(cancellationToken);
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteQuestionAsync(int id, CancellationToken cancellationToken)
    {
        try
        {
            await service.DeleteAsync(id, cancellationToken);
            return NoContent();
        }
        catch (NotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }
}
