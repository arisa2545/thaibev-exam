namespace ExamApi.Models;

public class Question
{
    public int Id { get; set; }

    public string QuestionText { get; set; } = string.Empty;

    public bool IsDeleted { get; set; }

    public DateTime CreatedDate { get; set; }

    public DateTime? UpdatedDate { get; set; }

    public List<Choice> Choices { get; set; } = [];
}
