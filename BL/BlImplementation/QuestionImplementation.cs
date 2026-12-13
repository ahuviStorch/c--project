using BL.BlApi;
using BL.BO;
using DalApi;
using DO;
using System.Linq;

namespace BL.BlImplementation;

internal class QuestionImplementation : BlApi.IQuestion
{
    private DalApi.IDal _dal = DalApi.Factory.Get;


    public int Create(BO.Question question)
    {
        if (question is null) throw new BL.BO.BlWrongInputException("Question cannot be null.");
        if (question.answers is null || question.answers.Count == 0)
            throw new BL.BO.BlWrongInputException("Question must have at least one answer.");
        if (question.correcctAns < 0 || question.correcctAns >= question.answers.Count)
            throw new BL.BO.BlWrongInputException(
                $"correcctAns index {question.correcctAns} is out of range (0..{question.answers.Count - 1}).");


        int questionId = _dal.Question.Create(question.ToDO());

        var newIds = (from ans in question.answers
                      select _dal.Answer.Create(new DO.Answer(0, questionId, ans.Content ?? "")))
                 .ToList();
        try
        {
            DO.Question doQuestion = _dal.Question.Read(questionId)!;
            _dal.Question.Update(doQuestion with { correcctAns = newIds[question.correcctAns] });
        }
        catch (DO.DalIdNotFoundException ex)
        {
            throw new BL.BO.BlIdNotFoundException($"Question with ID {questionId} does not exist.", ex);
        }

            return questionId;
    }

    public void Delete(int id)
    {
        try
        {

           
           

            foreach (var a in _dal.Answer.ReadAll(a => a is not null && a.QuestionId == id))
                _dal.Answer.Delete(a!.Id);


            _dal.Question.Delete(id);
        }
        catch (DO.DalIdNotFoundException ex)
        {
            throw new BL.BO.BlIdNotFoundException($"Question with ID {id} does not exist.", ex);
        }
    }

    public BO.Question? Read(int id)
    {
        DO.Question q;
        try
        {
            q = _dal.Question.Read(id)
             ?? throw new BL.BO.BlIdNotFoundException($"Question with ID {id} does not exist.");
            return q.FillAnswers(_dal);
        }
        catch (DO.DalIdNotFoundException ex)
        {
            throw new BL.BO.BlIdNotFoundException($"Question with ID {id} does not exist.", ex);
        }
    }

    public List<BO.Question?> ReadAll(Func<BO.Question, bool>? filter = null)
    {
        return _dal.Question.ReadAll()
            .Where(q => q is not null)
            .Select(q => q!.FillAnswers(_dal))
            .Where(q => filter == null || filter(q))
            .Select(q => (BO.Question?)q)
            .ToList();
    }

    public void Update(BO.Question question)
    {
        if (question is null) throw new BL.BO.BlWrongInputException("Question cannot be null.");
        if (question.answers is null || question.answers.Count == 0)
            throw new BL.BO.BlWrongInputException("Question must have at least one answer.");
        if (question.correcctAns < 0 || question.correcctAns >= question.answers.Count)
            throw new BL.BO.BlWrongInputException(
                $"correcctAns index {question.correcctAns} is out of range (0..{question.answers.Count - 1}).");

        try
        {
            // 1. מחיקת התשובות הישנות
            foreach (var a in _dal.Answer.ReadAll(a => a is not null && a.QuestionId == question.Id))
                _dal.Answer.Delete(a!.Id);

            // 2. יצירת התשובות החדשות — תוך שמירת ה-ids שיצאו להן

            var newIds = (from ans in question.answers
                          select _dal.Answer.Create(new DO.Answer(0, question.Id, ans.Content ?? "")))
                         .ToList();


            // 3. עדכון השאלה עצמה — עם המרת index→id (כמו ב-Create)
            DO.Question doQuestion = question.ToDO();
            doQuestion = doQuestion with { correcctAns = newIds[question.correcctAns] };


            _dal.Question.Update(doQuestion);
        }
        catch (DO.DalIdNotFoundException ex)
        {
            throw new BL.BO.BlIdNotFoundException($"Question with ID {question.Id} does not exist.", ex);
        }

    }
}