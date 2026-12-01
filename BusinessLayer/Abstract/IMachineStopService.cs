


using DTOLayer.Dtos.MachineDurationDTOs.MachineStopDTOs;

namespace BusinessLayer.Abstract
{
    public interface IMachineStopService : IGenericService<MachineStopDTO, CreateMachineStopDTO, UpdateMachineStopDTO>
    {
        public Task<List<MachineStopDTO>> GetWithDetails();


    }
}
