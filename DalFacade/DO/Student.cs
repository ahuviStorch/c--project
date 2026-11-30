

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
    public Student() : this(0,string.Empty, string.Empty, 0, 0) { }
    //public Student(int Id, string name,string code, int TestId, int Mark)
    //{
    //    this.Id = Id;
    //    this.Name = name;
    //    this.Test_Id = TestId;
    //    this.Mark = Mark;
    //    this.code = Id+""+TestId;
    //}

}
