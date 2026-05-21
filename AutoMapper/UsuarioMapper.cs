using AutoMapper;
using SistemaDeportivo.Dtos;
using SistemaDeportivo.Models;

namespace SistemaDeportivo.AutoMapper
{
    public class UsuarioMapper: Profile
    {
        public UsuarioMapper() 
        {
            CreateMap<Usuario, UsuarioDto>().ReverseMap();
            CreateMap<Usuario, CrearUsuarioDto>().ReverseMap();
            CreateMap<Usuario, ActualizarUsuarioDto>().ReverseMap();
            CreateMap<Actividad, ActividadDto>()
                .ForMember(dest => dest.EntrenadorNombre, opt => opt.MapFrom(src => src.Entrenador.Nombre));
            CreateMap<CrearActividadDto, Actividad>()
                .ForMember(dest => dest.CupoDisponible, opt => opt.MapFrom(src => src.CupoMaximo));
            CreateMap<ActualizarActividadDto, Actividad>();
            CreateMap<Reserva, ReservaDto>()
                .ForMember(dest => dest.ActividadNombre, opt => opt.MapFrom(src => src.Actividad.Nombre))
                .ForMember(dest => dest.HorarioInicio, opt => opt.MapFrom(src => src.Actividad.HorarioInicio))
                .ForMember(dest => dest.HorarioFin, opt => opt.MapFrom(src => src.Actividad.HorarioFin));
        }
    }
}
