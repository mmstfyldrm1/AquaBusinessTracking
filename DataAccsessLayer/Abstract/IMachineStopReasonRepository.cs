using EntityLayer.Concrete;

namespace DataAccsessLayer.Abstract
{
    public interface IMachineStopReasonRepository : IGenericRepository<DB_MachineStopReason>
    {
        public Task<List<DB_MachineStopReason>> GetWithDetails();
    }
}
