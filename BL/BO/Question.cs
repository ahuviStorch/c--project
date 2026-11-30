
namespace BL.BO;
public record Question(int Id,
    Subject Sub, 
    string content, 
    int correcctAns,
    List<Answer> answers
    )
{
    public Question() : this(0, Subject.Math, "", 0, new List<Answer>()) { }
}
