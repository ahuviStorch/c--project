namespace BL.BlApi;

public interface IStudent
{ 
     int Create(BO.Student student);
    BO.Student? Read(int id);
    List<BO.Student?> ReadAll(Func<BO.Student, bool>? filter = null);
    void Update(BO.Student student);
    void Delete(int id);
    public List<BO.Test> GetTestsForStudent(int studentId);
    public List<BO.Question> StartTest(BO.Student student);
    public int CheckTest(BO.Student student);
    

}
