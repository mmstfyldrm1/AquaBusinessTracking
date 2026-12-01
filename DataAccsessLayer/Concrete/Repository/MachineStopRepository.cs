using DataAccsessLayer.Abstract;
using EntityLayer.Concrete;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace DataAccsessLayer.Concrete.Repository
{
    public class MachineStopRepository : GenericRepository<DB_MachineStop>, IMachineStopRepository
    {
        private readonly AquaBusinessTrackingContext _context;
        public MachineStopRepository(AquaBusinessTrackingContext context, ILogger<GenericRepository<DB_MachineStop>> logger) : base(context, logger)
        {
            _context = context;
        }

        public async Task<List<DB_MachineStop>> GetWithDetails()
        {
            return await _context.Db_MachineStop
           .Include(x => x.Shift)
           .Include(x => x.StopPoint)
           .Include(x => x.StopReason)
           .Include(x => x.StopEquipment)
           .Include(x => x.AppUser)
            .OrderByDescending(x => x.RecId)
           .ToListAsync();
        }


    }
}
