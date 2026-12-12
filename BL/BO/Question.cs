namespace BL.BO;

public class Question
{
    public int Id { get; init; }
    public Subject Sub { get; init; }
    public string content { get; init; } = string.Empty;
    public int correcctAns { get; init; }
    public List<Answer> answers { get; init; } = new();

    public override string ToString() => this.ToStringProperty();
}