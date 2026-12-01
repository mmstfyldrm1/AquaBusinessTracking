using AutoMapper;
using BusinessLayer.Abstract;
using DataAccsessLayer.Abstract;
using DataAccsessLayer.Concrete.UoW;
using DTOLayer.Dtos.MachineDurationDTOs.MachineStopDTOs;
using EntityLayer.Concrete;

namespace BusinessLayer.Concrete
{
    public class MachineStopManager : GenericManager<DB_MachineStop, MachineStopDTO, CreateMachineStopDTO, UpdateMachineStopDTO>, IMachineStopService
    {
        private readonly IMachineStopRepository _repo;
        public MachineStopManager(IUnitOfWork uow, IMapper mapper, IMachineStopRepository repo) : base(uow, mapper)
        {
            _repo = repo;
        }

        public async Task<List<MachineStopDTO>> GetWithDetails()
        {
            var result = await _repo.GetWithDetails();
            var dto = _mapper.Map<List<MachineStopDTO>>(result);
            return (dto);
        }


    }
}
