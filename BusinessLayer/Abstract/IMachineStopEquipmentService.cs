using DTOLayer.Dtos.MachineDurationDTOs.MachineStopEquipmentDTOs;

namespace BusinessLayer.Abstract
{
    public interface IMachineStopEquipmentService : IGenericService<MachineStopEquipmentDto, CreateMachineStopEquipmentDto, UpdateMachineStopEquipmentDto>
    {
        public Task<IEnumerable<MachineStopEquipmentDto>> GetWithDetails();
    }
}
