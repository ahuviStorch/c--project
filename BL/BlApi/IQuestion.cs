

namespace BL.BlApi;

public interface IQuestion
{
     int Create(BO.Question question);
    BO.Question? Read(int id);
    List<BO.Question?> ReadAll(Func<BO.Question, bool>? filter = null);
    void Update(BO.Question question);
    void Delete(int id);
}
