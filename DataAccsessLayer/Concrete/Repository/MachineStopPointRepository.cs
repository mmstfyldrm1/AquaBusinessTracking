using DataAccsessLayer.Abstract;
using EntityLayer.Concrete;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace DataAccsessLayer.Concrete.Repository
{
    public class MachineStopPointRepository : GenericRepository<DB_MachineStopPoint>, IMachineStopPointRepository
    {
        private readonly AquaBusinessTrackingContext _context;
        public MachineStopPointRepository(AquaBusinessTrackingContext context, ILogger<GenericRepository<DB_MachineStopPoint>> logger) : base(context, logger)
        {
            _context = context;
        }

        public async Task<List<DB_MachineStopPoint>> GetWithDetails()
        {
            return await _context.Db_MachineStopPoint
           .Include(x => x.Shift)
           .Include(x => x.AppUser)
            .OrderByDescending(x => x.RecId)
           .ToListAsync();
        }
    }
}