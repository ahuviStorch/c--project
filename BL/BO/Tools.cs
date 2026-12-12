using System.Reflection;
using System.Collections;
namespace BL.BO;

internal static class Tools
{
    // ===== ToStringProperty =====
    public static string ToStringProperty(this Object obj)
    {
        if (obj is null) return "null";
        string res = "";
        foreach (var property in obj.GetType().GetProperties())
        {
            var value = property.GetValue(obj);
            if (value is IEnumerable enumerable && value is not string)
            {
                var items = string.Join(", ", enumerable.Cast<object?>());
                res += $"{property.Name}: [{items}]\n";
            }
            else
                res += $"{property.Name}: {value}\n";
        }
        return res;
    }

    // ===== DO → BO =====
    public static BL.BO.Student ToBO(this DO.Student s) => new BL.BO.Student
    {
        Id = s.Id,
        code = s.code,
        Name = s.Name,
        Test_Id = s.Test_Id,
        Mark = s.Mark
    };

    public static BL.BO.Test ToBO(this DO.Test t) => new BL.BO.Test
    {
        Id = t.Id,
        Sub = (BL.BO.Subject)t.Sub,
        Date = t.Date,
        QuestNum = t.QuestNum
    };

    public static BL.BO.Question ToBO(this DO.Question q) => new BL.BO.Question
    {
        Id = q.Id,
        Sub = (BL.BO.Subject)q.Sub,
        content = q.content,
        correcctAns = q.correcctAns
    };

    public static BL.BO.Answer ToBO(this DO.Answer a) => new BL.BO.Answer
    {
        Id = a.Id,
        QuestionId = a.QuestionId,
        Content = a.Content
    };

    public static BL.BO.QuestionForStudent ToBO(this DO.AnsToStudent a) => new BL.BO.QuestionForStudent
    {
        QuestionId = a.AnswerId,   // ב-DO השדה נקרא AnswerId אך מייצג מזהה שאלה
        SelectedAnswerId = a.SelectedAnswerId
    };

    // ===== BO → DO =====
    public static DO.Student ToDO(this BL.BO.Student s) => new DO.Student
    {
        Id = s.Id,
        code = s.code,
        Name = s.Name,
        Test_Id = s.Test_Id,
        Mark = s.Mark
    };

    public static DO.Test ToDO(this BL.BO.Test t) => new DO.Test
    {
        Id = t.Id,
        Sub = (DO.Subject)t.Sub,
        Date = t.Date,
        QuestNum = t.QuestNum
    };

    public static DO.Question ToDO(this BL.BO.Question q) => new DO.Question
    {
        Id = q.Id,
        Sub = (DO.Subject)q.Sub,
        content = q.content,
        correcctAns = q.correcctAns
    };

    public static DO.Answer ToDO(this BL.BO.Answer a) => new DO.Answer
    {
        Id = a.Id,
        QuestionId = a.QuestionId,
        Content = a.Content
    };

    public static DO.AnsToStudent ToDO(this BL.BO.QuestionForStudent q, int studentId, int testId) => new DO.AnsToStudent
    {
        id = 0,
        StudentId = studentId,
        TestId = testId,
        AnswerId = q.QuestionId,
        SelectedAnswerId = q.SelectedAnswerId
    };

    // DO.Answer → BO.Answer, כולל השוואה לתשובה הנכונה
    public static BL.BO.Answer ToBO(this DO.Answer a, int correctAnswerId) => new BL.BO.Answer
    {
        Id = a.Id,
        QuestionId = a.QuestionId,
        Content = a.Content,
        CorrectAns = a.Id == correctAnswerId
    };

    public static BL.BO.Question FillAnswers(this DO.Question doQuestion, DalApi.IDal dal)
    {
        var bo = doQuestion.ToBO();
        return new BL.BO.Question
        {
            Id = bo.Id,
            Sub = bo.Sub,
            content = bo.content,
            correcctAns = bo.correcctAns,
            answers = dal.Answer.ReadAll(a => a is not null && a.QuestionId == doQuestion.Id)
                          .Select(a => a!.ToBO(doQuestion.correcctAns))
                          .ToList()
        };
    }
}