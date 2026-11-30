

namespace BL.BO;

public record AnsToStudent
   (
       int AnswerId,
       int SelectedAnswerId
   )
{
    // Empty constructor (no parameters) - required according to the instructions
    public AnsToStudent() : this(0, 0) { }
}