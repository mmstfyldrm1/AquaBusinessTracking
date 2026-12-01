using AutoMapper;
using BusinessLayer.Abstract;
using DataAccsessLayer.Abstract;
using DataAccsessLayer.Concrete.UoW;
using DTOLayer.Dtos.MachineStopDTOs.MachineStopReasonDTO;
using EntityLayer.Concrete;

namespace BusinessLayer.Concrete
{
    public class MachineStopReasonManager : GenericManager<DB_MachineStopReason, MachineStopReasonDTO, CreateMachineStopReasonDTO, UpdateMachineStopReasonDTO>, IMachineStopReasonService
    {
        private readonly IMachineStopReasonRepository _machineStopReasonRepository;
        public MachineStopReasonManager(IUnitOfWork uow, IMapper mapper, IMachineStopReasonRepository machineStopReasonRepository) : base(uow, mapper)
        {
            _machineStopReasonRepository = machineStopReasonRepository;
        }

        public async Task<List<MachineStopReasonDTO>> GetWithDetails()
        {
            var result = await _machineStopReasonRepository.GetWithDetails();
            return _mapper.Map<List<MachineStopReasonDTO>>(result);
        }
    }
}