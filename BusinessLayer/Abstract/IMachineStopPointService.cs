using DTOLayer.Dtos.MachineStopDTOs.MachineStopPointDTOs;
using DTOLayer.DTOs.MachineStopDTOs;

namespace BusinessLayer.Abstract
{
    public interface IMachineStopPointService : IGenericService<MachineStopPointDTO, CreateMachineStopPointDTO, UpdateMachineStopPointDTO>
    {
        public Task<List<MachineStopPointDTO>> GetWithDetails();
    }
}
