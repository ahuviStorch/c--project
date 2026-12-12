namespace BL.BO;

public class Student
{
    public int Id { get; init; }
    public string code { get; init; } = string.Empty;
    public string Name { get; init; } = string.Empty;
    public int Test_Id { get; init; }
    public int Mark { get; init; }
    public List<QuestionForStudent> questions { get; init; } = new();

    public override string ToString() => this.ToStringProperty();
}