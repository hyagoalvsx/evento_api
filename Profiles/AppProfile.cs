using AutoMapper;
using eventos_api.Dtos;
using eventos_api.Dtos.Responses;
using eventos_api.Entities;

namespace eventos_api.Profiles
{
    public class AppProfile : Profile
    {
        public AppProfile()
        {
            // Artista (colocando pra nao se perderkkkk)
            CreateMap<ArtistaDto, Artista>();
            CreateMap<Artista, ArtistaResponseDto>();

            // Cliente
            CreateMap<ClienteDto, Cliente>();
            CreateMap<Cliente, ClienteResponseDto>();

            // Local
            CreateMap<LocalDto, Local>();
            CreateMap<Local, LocalResponseDto>();

            // Evento
            CreateMap<EventoDto, Evento>();
            CreateMap<Evento, EventoResponseDto>();

            // Ingresso
            CreateMap<IngressoDto, Ingresso>();
            CreateMap<Ingresso, IngressoResponseDto>();
        }
    }
}