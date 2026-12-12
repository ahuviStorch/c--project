
using BL.BO;
using DalApi;
using DO;

namespace BL.BlImplementation
{
    internal class TestImplementation : BlApi.ITest
    {
      private DalApi.IDal _dal = DalApi.Factory.Get;
        public int Create(BO.Test test)
        {
          if (test is null) throw new ArgumentNullException(nameof(test));
        _dal.Test.Create(test.ToDO());
        return test.Id;
        }

        public void Delete(int id)
        {
            _dal.Test.Delete(id);
        }

        public BO.Test Read(int id)
        {
            return _dal.Test.Read(id)?.ToBO() ?? throw new Exception($"Test with ID {id} does not exist.");
        }

        public void Update(BO.Test test)
        {
        _dal.Test.Update(test.ToDO());
        }

public List<BO.Test?> ReadAll(Func<BO.Test, bool>? filter = null)
{
    return _dal.Test.ReadAll()
        .Select(t => t?.ToBO())
        .Where(t => t is not null && (filter == null || filter(t)))
        .ToList();
}



    }
}
