namespace BL.BO;

public class Answer
{
    public int Id { get; init; }
    public int QuestionId { get; init; }
    public string Content { get; init; } = string.Empty;
    public bool CorrectAns { get; init; }

    public override string ToString() => this.ToStringProperty();
}