

namespace BL.BlApi;

public interface ITest
{
     int Create(BO.Test test);
    BO.Test? Read(int id);
    List<BO.Test?> ReadAll(Func<BO.Test, bool>? filter = null);
    void Update(BO.Test test);
    void Delete(int id);
}
