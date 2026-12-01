using AutoMapper;
using BusinessLayer.Abstract;
using DataAccsessLayer.Abstract;
using DataAccsessLayer.Concrete.UoW;
using DTOLayer.Dtos.MachineDurationDTOs.MachineStopEquipmentDTOs;
using EntityLayer.Concrete;

namespace BusinessLayer.Concrete
{
    public class MachineStopEquipmentManager : GenericManager<DB_MachineStopEquipment, MachineStopEquipmentDto, CreateMachineStopEquipmentDto, UpdateMachineStopEquipmentDto>, IMachineStopEquipmentService
    {
        private readonly IMachineStopEquipmentRepository _machineStopEquipmentRepository;
        public MachineStopEquipmentManager(IUnitOfWork uow, IMapper mapper, IMachineStopEquipmentRepository machineStopEquipmentRepository) : base(uow, mapper)
        {
            _machineStopEquipmentRepository = machineStopEquipmentRepository;
        }

        public async Task<IEnumerable<MachineStopEquipmentDto>> GetWithDetails()
        {
            var result = await _machineStopEquipmentRepository.GetWithDetails();
            return _mapper.Map<IEnumerable<MachineStopEquipmentDto>>(result);
        }
    }
}
