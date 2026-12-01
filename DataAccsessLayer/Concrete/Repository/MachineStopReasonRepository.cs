using DataAccsessLayer.Abstract;
using EntityLayer.Concrete;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace DataAccsessLayer.Concrete.Repository
{
    public class MachineStopReasonRepository : GenericRepository<DB_MachineStopReason>, IMachineStopReasonRepository
    {
        private readonly AquaBusinessTrackingContext _context;
        public MachineStopReasonRepository(AquaBusinessTrackingContext context, ILogger<GenericRepository<DB_MachineStopReason>> logger) : base(context, logger)
        {
            _context = context;
        }

        public async Task<List<DB_MachineStopReason>> GetWithDetails()
        {
            return await _context.Db_MachineStopReason
           .Include(x => x.Shift)
           .Include(x => x.AppUser)
            .OrderByDescending(x => x.RecId)
           .ToListAsync();
        }


    }
}