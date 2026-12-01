using BusinessLayer.Abstract.Integrations;
using DataAccsessLayer.Concrete.UoW;
using DTOLayer.Dtos.Integrations;
using EntityLayer.Concrete;
using Microsoft.EntityFrameworkCore;

namespace BusinessLayer.Concrete.Integrations
{
    public class PlcService : IPlcService
    {
        private readonly IUnitOfWork _uow;

        public PlcService(IUnitOfWork uow) => _uow = uow;
        public async Task<List<PlcReadingDto>> GetLastReadingsAsync(int machineId, int count = 50)
        {
            var tags = await _uow.Repository<DB_PlcTags>().Query()
                .Where(t => t.MachineId == machineId && t.IsActive)
                .ToListAsync();

            if (tags.Count == 0) return new List<PlcReadingDto>();

            var tagIds = tags.Select(t => t.RecId).ToList();

            var lastReadings = await _uow.Repository<DB_PlcReading>().Query()
                .Where(r => tagIds.Contains(r.PlcTagId))
                .GroupBy(r => r.PlcTagId)
                .Select(g => g.OrderByDescending(r => r.ReadingTime).FirstOrDefault())
                .ToListAsync();

            var tagMap = tags.ToDictionary(t => t.RecId);

            return lastReadings
                .Where(r => r != null)
                .Select(r =>
                {
                    var tag = tagMap[r.PlcTagId];
                    return new PlcReadingDto
                    {
                        DisplayName = tag.DisplayName,
                        Group = tag.Group,
                        Unit = tag.Unit,
                        Value = r.Value,
                        ReadingTime = r.ReadingTime
                    };
                })
                .ToList();
        }


        public async Task<List<PlcReadingDto>> GetMachineAndTagsByDate(int machineId, DateTime startDate, DateTime endDate)
        {
            var tags = (await _uow.Repository<DB_PlcTags>().TGetAll())
                .Where(t => t.MachineId == machineId && t.IsActive)
                .ToList();

            var readings = (await _uow.Repository<DB_PlcReading>().TGetAll())
                .Where(r =>
                    r.ReadingTime >= startDate &&
                    r.ReadingTime <= endDate &&
                    tags.Select(t => t.RecId).Contains(r.PlcTagId))
                .OrderBy(r => r.ReadingTime)
                .ToList();

            var result = readings.Select(r =>
            {
                var tag = tags.First(t => t.RecId == r.PlcTagId);

                return new PlcReadingDto
                {
                    DisplayName = tag.DisplayName,
                    Group = tag.Group,
                    Unit = tag.Unit,
                    Value = r.Value,
                    ReadingTime = r.ReadingTime
                };
            }).ToList();

            return result;
        }

        public async Task<List<DB_PlcMachine>> GetActiveMachinesAsync()
            => (await _uow.Repository<DB_PlcMachine>().TGetAll())
                .Where(m => m.IsActive)
                .ToList();
    }
}

