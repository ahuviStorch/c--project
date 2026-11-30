

using DalApi;

namespace DO;

public record Student
(
    int Id,
    string code ,
    string Name,
    int Test_Id,
    int Mark
)
{
    // Empty constructor (no parameters) - required according to the instructions
    public Student() : this(0, string.Empty, string.Empty, 0, 0) {
        code = Id + "" + Test_Id;
    }
}
