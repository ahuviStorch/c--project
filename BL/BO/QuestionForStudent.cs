namespace BL.BO;

public class QuestionForStudent
{
    public int QuestionId { get; init; }
    public int SelectedAnswerId { get; init; }

    public override string ToString() => this.ToStringProperty();
}