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
        if (question is null) throw new ArgumentNullException(nameof(question));

        int questionId = _dal.Question.Create(question.ToDO());

        var newIds = new List<int>();
        foreach (var ans in question.answers)
            newIds.Add(_dal.Answer.Create(new DO.Answer(0, questionId, ans.Content ?? "")));

        if (question.answers.Count > 0 && question.correcctAns >= 0 && question.correcctAns < newIds.Count)
        {
            DO.Question q = _dal.Question.Read(questionId)!;
            _dal.Question.Update(q with { correcctAns = newIds[question.correcctAns] });
        }
        return questionId;
    }

    public void Delete(int id)
    {
        foreach (var a in _dal.Answer.ReadAll(a => a is not null && a.QuestionId == id))
            _dal.Answer.Delete(a!.Id);

        _dal.Question.Delete(id);
    }

    public BO.Question? Read(int id)
    {
        DO.Question q = _dal.Question.Read(id)
            ?? throw new Exception($"Question with ID {id} does not exist.");
        return q.FillAnswers(_dal);
    }

    public List<BO.Question?> ReadAll(Func<BO.Question, bool>? filter = null)
    {
        return _dal.Question.ReadAll()
            .Where(q => q is not null)
            .Select(q => q!.FillAnswers(_dal))
            .Where(q => filter == null || filter(q))
            .Select(q => (BO.Question?)q)
            .ToList();    }

    public void Update(BO.Question question)
    {
        if (question is null) throw new ArgumentNullException(nameof(question));

        foreach (var a in _dal.Answer.ReadAll(a => a is not null && a.QuestionId == question.Id))
            _dal.Answer.Delete(a!.Id);

        _dal.Question.Update(question.ToDO());

        foreach (var ans in question.answers)
            _dal.Answer.Create(new DO.Answer(0, question.Id, ans.Content ?? ""));
    }
}