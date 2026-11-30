
namespace BL.BO;


public record Answer
(
    int Id,
int QuestionId,
    string Content,
    bool correctAns
)
{
    public Answer() : this(0, 0, string.Empty,false) { }
}