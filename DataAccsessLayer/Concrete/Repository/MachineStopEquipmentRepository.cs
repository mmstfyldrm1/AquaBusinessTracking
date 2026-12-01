using DataAccsessLayer.Abstract;
using EntityLayer.Concrete;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace DataAccsessLayer.Concrete.Repository
{
    public class MachineStopEquipmentRepository : GenericRepository<DB_MachineStopEquipment>, IMachineStopEquipmentRepository
    {
        private readonly AquaBusinessTrackingContext _context;
        public MachineStopEquipmentRepository(AquaBusinessTrackingContext context, ILogger<GenericRepository<DB_MachineStopEquipment>> logger) : base(context, logger)
        {
            _context = context;
        }

        public async Task<IEnumerable<DB_MachineStopEquipment>> GetWithDetails()
        {
            return await _context.Db_MachineStopEquipment
                .Include(x => x.Shift)
                .Include(x => x.AppUser)
                 .OrderByDescending(x => x.RecId)
                .ToListAsync();
        }
    }
}

