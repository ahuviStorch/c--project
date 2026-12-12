

namespace BL.BlApi;

public interface IBl
{
    IStudent Student { get; }
    IQuestion Question { get; }
    ITest Test { get; }
}
