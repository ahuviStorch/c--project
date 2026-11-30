

using System.Collections;

namespace BL.BO;
public record Student
(
    int Id,
    string code,
    string Name,
    int Test_Id,
    int Mark,
    List<AnsToStudent> questions
)
{
    // Empty constructor (no parameters) - required according to the instructions
    public Student() : this(0, string.Empty, string.Empty, 0, 0, new List<AnsToStudent>()) {
        code = Id + "" + Test_Id;
    }
}
   