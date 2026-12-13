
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
            if (test is null) throw new BL.BO.BlWrongInputException("Test cannot be null.");
            return _dal.Test.Create(test.ToDO());
        }

        public void Delete(int id)
        {
            try { _dal.Test.Delete(id); }
            catch (DO.DalIdNotFoundException ex)
            {
                throw new BL.BO.BlIdNotFoundException($"Test with ID {id} does not exist.", ex);
            }
        }

        public BO.Test Read(int id)
        {
            try
            {
                return _dal.Test.Read(id)?.ToBO() ?? throw new BlIdNotFoundException($"Test with ID {id} does not exist.");
            }
            catch (DO.DalIdNotFoundException ex)
            {
                throw new BL.BO.BlIdNotFoundException($"Test with ID {id} does not exist.", ex);
            }
        }

        public void Update(BO.Test test)
        {
            if (test is null) throw new BL.BO.BlWrongInputException("Test cannot be null.");
            try
            {
                _dal.Test.Update(test.ToDO());
            }
            catch (DO.DalIdNotFoundException ex)
            {
                throw new BL.BO.BlIdNotFoundException($"Test with ID {test.Id} does not exist.", ex);
            }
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
