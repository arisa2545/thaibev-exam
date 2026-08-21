using ExamApi.DTOs;
using ExamApi.Exceptions;
using ExamApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace ExamApi.Controllers;

[ApiController]
[Route("api/questions")]
public class QuestionController(IQuestionService questionService) : ControllerBase
{
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult>  CreateQuestionAsync(CreateQuestionRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var id = await questionService.CreateAsync(request, cancellationToken);
            return StatusCode(StatusCodes.Status201Created, new { id });
        }
        catch (ValidationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }

    }
}
