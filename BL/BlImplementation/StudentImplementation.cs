
using BL.BO;
using DalApi;
using DO;
using System.Collections.Generic;

namespace BL.BlImplementation;

internal class StudentImplementation : BlApi.IStudent
{
    private DalApi.IDal _dal = DalApi.Factory.Get;
    public int CheckTest(BO.Student student)
    {
        if (student == null) throw new ArgumentNullException(nameof(student));

        DO.Student? doStudent = _dal.Student.Read(student.Id)
            ?? throw new Exception($"Student with ID {student.Id} does not exist.");

        if (student.questions == null || student.questions.Count == 0)
        {
            _dal.Student.Update(doStudent with { Mark = 0 });
                    return 0;

        }

        int correctAnswersCount = 0;

        foreach (var q in student.questions)
        {


            DO.Question? doQuestion = _dal.Question.Read(q.QuestionId)
                ?? throw new Exception($"Question with ID {q.QuestionId} does not exist.");

            if (q.SelectedAnswerId == doQuestion.correcctAns)
                correctAnswersCount++;
            _dal.AnsToStudent.Create(q.ToDO(student.Id, doStudent.Test_Id));


        }
        int mark = (int)Math.Round((double)correctAnswersCount / student.questions.Count * 100);
      
            _dal.Student.Update(doStudent with { Mark = mark});
        
        return mark;
    }

    public int Create(BO.Student student)
    {
        if (student is null) throw new ArgumentNullException(nameof(student));
        _dal.Student.Create(student.ToDO());
        return student.Id;
    }

    public void Delete(int id)
    {
        _dal.Student.Delete(id);
    }

 public List<BO.Test> GetTestsForStudent(int studentId)
{
List<DO.Student?> listStudents = _dal.Student
.ReadAll(s => s is not null && s.Id == studentId && s.Mark < 70)
.ToList();

List<BO.Test> result = new List<BO.Test>();
foreach (var student in listStudents)
        {
             DO.Test? test = _dal.Test.Read(student!.Test_Id);
             if(test is not null && test.Date > DateTime.Now)
             result.Add(test.ToBO());
        }
        return result;

}

    public BO.Student? Read(int id)
    {
       return _dal.Student.Read(id)?.ToBO();
    }

    public List<BO.Student?> ReadAll(Func<BO.Student, bool>? filter = null)
    {
        return _dal.Student.ReadAll(filter == null ? null : (Func<DO.Student, bool>)(s => filter(s.ToBO())))
            .Select(s => s?.ToBO())
            .ToList();
    }

    public List<BO.Question> StartTest(BO.Student student)
    {
        DO.Test? test = _dal.Test.Read(student.Test_Id)
        ?? throw new Exception($"Test with ID {student.Test_Id} does not exist.");

        var allList = _dal.Question.ReadAll(q => q is not null && q.Sub == test.Sub)
                                  .Select(q => q!.FillAnswers(_dal))
                                  .ToList();
        Random rnd = new Random();

        List<BO.Question> selected = allList
            .OrderBy(x => rnd.Next())
            .Take(test.QuestNum)
            .ToList();
        return selected;

    }

    public void Update(BO.Student student)
    {
        _dal.Student.Update(student.ToDO());
    }
}
