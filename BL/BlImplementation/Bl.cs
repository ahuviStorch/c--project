namespace BL.BlImplementation;

internal class Bl : BlApi.IBl
{
    public BlApi.IStudent Student { get; } = new StudentImplementation();
    public BlApi.IQuestion Question { get; } = new QuestionImplementation();
    public BlApi.ITest Test { get; } = new TestImplementation();
}