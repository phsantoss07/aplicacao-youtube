using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using aplicacao_yotube.Models;
using AutoMapper;

namespace aplicacao_yotube
{
public class MappingProfile : Profile
{
    public MappingProfile()
    {
        // Model -> DTO de Saída (Para visualização)
        CreateMap<Video, VideoOutputDto>()
            .ForMember(dest => dest.Url, opt => opt.MapFrom(src => $"https://www.youtube.com/watch?v={src.YoutubeId}"));

        // DTO de Entrada -> Model (O InputDto é muito simples, o serviço preenche o restante)
        // Isso não é estritamente necessário se você fizer o mapeamento manual no Controller,
        // mas é a prática recomendada.
        CreateMap<VideoInputDto, Video>();
    }
}
}