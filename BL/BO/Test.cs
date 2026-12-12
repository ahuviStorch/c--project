namespace BL.BO;

public class Test
{
    public int Id { get; init; }
    public Subject Sub { get; init; }
    public DateTime Date { get; init; }
    public int QuestNum { get; init; }

    public override string ToString() => this.ToStringProperty();
}