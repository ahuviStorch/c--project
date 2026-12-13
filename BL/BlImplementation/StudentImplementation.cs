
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
        if (student is null) throw new BL.BO.BlWrongInputException("Student cannot be null.");
        DO.Student? doStudent;
        try
        {
            doStudent = _dal.Student.Read(student.Id)??
                throw new BL.BO.BlIdNotFoundException($"Student with ID {student.Id} does not exist.");
        }
        catch (DO.DalIdNotFoundException ex)
        {
            throw new BL.BO.BlIdNotFoundException($"Student with ID {student.Id} does not exist.", ex);
        }

        if (student.questions == null || student.questions.Count == 0)
        {
            _dal.Student.Update(doStudent with { Mark = 0 });
                    return 0;
        }

        int correctAnswersCount = 0;

        foreach (var q in student.questions)
        {
            DO.Question? doQuestion;
            try
            {
                doQuestion = _dal.Question.Read(q.QuestionId)
                    ?? throw new BL.BO.BlIdNotFoundException($"Question with ID {q.QuestionId} does not exist.");
            }
            catch (DO.DalIdNotFoundException ex)
            {
                throw new BL.BO.BlIdNotFoundException($"Question with ID {q.QuestionId} does not exist.", ex);
            }
            if (q.SelectedAnswerId == doQuestion.correcctAns)
                correctAnswersCount++;
            _dal.AnsToStudent.Create(q.ToDO(student.Id, student.Test_Id));


        }
        int mark = (int)Math.Round((double)correctAnswersCount / student.questions.Count * 100);
      
            _dal.Student.Update(doStudent with { Mark = mark});
        
        return mark;
    }

    public int Create(BO.Student student)
    {
        if (student is null) throw new BL.BO.BlWrongInputException("Student cannot be null.");
        try
        {
            _dal.Student.Create(student.ToDO());
            return student.Id;
        }

catch (DO.DalIdAlreadyExistException ex)
        {
            throw new BL.BO.BlIdAlreadyExistException($"Student with ID {student.Id} already exists.", ex);
            }
        
    }

    public void Delete(int id)
    {
        try
        {
            _dal.Student.Delete(id);
        }
        catch (DO.DalIdNotFoundException ex)
        {
            throw new BL.BO.BlIdNotFoundException($"Student with ID {id} does not exist.", ex);
        }
    }

 public List<BO.Test> GetTestsForStudent(int studentId)
{
        var listStudents = _dal.Student
        .ReadAll(s => s is not null && s.Id == studentId && s.Mark < 70);

        var query = from s in listStudents
                    select _dal.Test.Read(t => t is not null && t.Id == s!.Test_Id);
                   
         return (from test in query
                    where test is not null && test.Date > DateTime.Now
                    select test.ToBO()).ToList();

}

    public BO.Student? Read(int id)
    {
        try
        {
            return _dal.Student.Read(id)?.ToBO();
        }
        catch (DO.DalIdNotFoundException ex)
        {
            throw new BL.BO.BlIdNotFoundException($"Student with ID {id} does not exist.", ex);
        }
    }

    public List<BO.Student?> ReadAll(Func<BO.Student, bool>? filter = null)
    {
        return (from s in _dal.Student.ReadAll()
                where s is not null && (filter == null || filter(s.ToBO()))
                select s.ToBO()).ToList();
    }

    public List<BO.Question> StartTest(BO.Student student)
    {
        DO.Test? test;
        try
        {
             test = _dal.Test.Read(student.Test_Id)
            ?? throw new BlIdNotFoundException($"Test with ID {student.Test_Id} does not exist.");
        }
        catch (DO.DalIdNotFoundException ex)
        {
            throw new BL.BO.BlIdNotFoundException($"Test with ID {student.Test_Id} does not exist.", ex);
        }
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
        if (student is null) throw new BL.BO.BlWrongInputException("Student cannot be null."); try
        {
            _dal.Student.Update(student.ToDO());
        }
        catch (DO.DalIdNotFoundException ex)
        {
            throw new BL.BO.BlIdNotFoundException($"Student with ID {student.Id} does not exist.", ex);
        }
    }
}
