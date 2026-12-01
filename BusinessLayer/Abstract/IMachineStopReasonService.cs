using DTOLayer.Dtos.MachineStopDTOs.MachineStopReasonDTO;

namespace BusinessLayer.Abstract
{
    public interface IMachineStopReasonService : IGenericService<MachineStopReasonDTO, CreateMachineStopReasonDTO, UpdateMachineStopReasonDTO>
    {
        public Task<List<MachineStopReasonDTO>> GetWithDetails();
    }
}
