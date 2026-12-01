using AutoMapper;
using DTOLayer.Dtos.MachineDurationDTOs.MachineStopDTOs;
using DTOLayer.Dtos.MachineDurationDTOs.MachineStopEquipmentDTOs;
using DTOLayer.Dtos.MachineStopDTOs.MachineStopPointDTOs;
using DTOLayer.Dtos.MachineStopDTOs.MachineStopReasonDTO;
using DTOLayer.DTOs.MachineStopDTOs;
using EntityLayer.Concrete;

namespace DTOLayer.MappingProfiles.MachineStop
{
    public class MachineStopMappingProfile : Profile
    {
        public MachineStopMappingProfile()
        {
            CreateMap<DB_MachineStop, CreateMachineStopDTO>().ReverseMap();
            CreateMap<DB_MachineStop, UpdateMachineStopDTO>().ReverseMap();
            CreateMap<DB_MachineStop, MachineStopDTO>().ReverseMap();
            CreateMap<DB_MachineStop, MachineStopDTO>()
                .ForMember(x => x.ShiftName,
                    x => x.MapFrom(s => s.Shift != null ? s.Shift.ShiftName : null))
                .ForMember(x => x.CreatedByName,
                    x => x.MapFrom(s => s.AppUser != null ? s.AppUser.UserName : null))
                 .ForMember(x => x.StopEquipmentName,
                    x => x.MapFrom(s => s.StopEquipment != null ? s.StopEquipment.EquipmentName : null))
             .ForMember(x => x.StopPointName,
                    x => x.MapFrom(s => s.StopPoint != null ? s.StopPoint.PointName : null))

            .ForMember(x => x.StopReasonName,
                    x => x.MapFrom(s => s.StopReason != null ? s.StopReason.ReasonName : null));


            CreateMap<DB_MachineStopPoint, CreateMachineStopPointDTO>().ReverseMap();
            CreateMap<DB_MachineStopPoint, UpdateMachineStopPointDTO>().ReverseMap();
            CreateMap<DB_MachineStopPoint, MachineStopPointDTO>().ReverseMap();
            CreateMap<DB_MachineStopPoint, MachineStopPointDTO>()
                .ForMember(x => x.ShiftName,
                    x => x.MapFrom(s => s.Shift != null ? s.Shift.ShiftName : null))
                .ForMember(x => x.CreatedByName,
                    x => x.MapFrom(s => s.AppUser != null ? s.AppUser.UserName : null));


            CreateMap<DB_MachineStopReason, CreateMachineStopReasonDTO>().ReverseMap();
            CreateMap<DB_MachineStopReason, UpdateMachineStopReasonDTO>().ReverseMap();
            CreateMap<DB_MachineStopReason, MachineStopReasonDTO>().ReverseMap();
            CreateMap<DB_MachineStopReason, MachineStopReasonDTO>()
                .ForMember(x => x.ShiftName,
                    x => x.MapFrom(s => s.Shift != null ? s.Shift.ShiftName : null))
                .ForMember(x => x.CreatedByName,
                    x => x.MapFrom(s => s.AppUser != null ? s.AppUser.UserName : null));


            CreateMap<DB_MachineStopEquipment, CreateMachineStopEquipmentDto>().ReverseMap();
            CreateMap<DB_MachineStopEquipment, UpdateMachineStopEquipmentDto>().ReverseMap();
            CreateMap<DB_MachineStopEquipment, MachineStopEquipmentDto>().ReverseMap();
            CreateMap<DB_MachineStopEquipment, MachineStopEquipmentDto>()
                .ForMember(x => x.ShiftName,
                    x => x.MapFrom(s => s.Shift != null ? s.Shift.ShiftName : null))
                .ForMember(x => x.CreatedByName,
                    x => x.MapFrom(s => s.AppUser != null ? s.AppUser.UserName : null));


        }
    }
}
