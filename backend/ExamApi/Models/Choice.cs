namespace ExamApi.Models;

public class Choice
{
    public int Id { get; set; }

    public int QuestionId { get; set; }

    /// <summary>ลำดับตัวเลือก 1-4</summary>
    public int ChoiceNo { get; set; }

    public string ChoiceText { get; set; } = string.Empty;

    public Question? Question { get; set; }
}
