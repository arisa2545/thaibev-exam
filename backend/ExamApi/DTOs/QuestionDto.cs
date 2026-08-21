namespace ExamApi.DTOs;

public class QuestionDto
{
    public int Id { get; set; }

    public string QuestionText { get; set; } = string.Empty;
    
    public List<ChoiceDto> Choices { get; set; } = [];
}
