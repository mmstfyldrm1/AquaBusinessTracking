using EntityLayer.Concrete;

namespace DataAccsessLayer.Abstract
{
    public interface IMachineStopEquipmentRepository : IGenericRepository<DB_MachineStopEquipment>
    {
        public Task<IEnumerable<DB_MachineStopEquipment>> GetWithDetails();
    }
}
