using EntityLayer.Concrete;

namespace DataAccsessLayer.Abstract
{
    public interface IMachineStopPointRepository : IGenericRepository<DB_MachineStopPoint>
    {
        public Task<List<DB_MachineStopPoint>> GetWithDetails();
    }
}
