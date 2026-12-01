using AutoMapper;
using BusinessLayer.Abstract;
using DataAccsessLayer.Abstract;
using DataAccsessLayer.Concrete.UoW;
using DTOLayer.Dtos.MachineStopDTOs.MachineStopPointDTOs;
using DTOLayer.DTOs.MachineStopDTOs;
using EntityLayer.Concrete;

namespace BusinessLayer.Concrete
{
    public class MachineStopPointManager : GenericManager<DB_MachineStopPoint, MachineStopPointDTO, CreateMachineStopPointDTO, UpdateMachineStopPointDTO>, IMachineStopPointService
    {
        private readonly IMachineStopPointRepository _machineStopPointRepository;
        public MachineStopPointManager(IUnitOfWork uow, IMapper mapper, IMachineStopPointRepository machineStopPointRepository) : base(uow, mapper)
        {
            _machineStopPointRepository = machineStopPointRepository;
        }



        public async Task<List<MachineStopPointDTO>> GetWithDetails()
        {
            var result = await _machineStopPointRepository.GetWithDetails();
            return _mapper.Map<List<MachineStopPointDTO>>(result);
        }


    }
}
