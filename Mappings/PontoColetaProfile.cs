using AutoMapper;
using PontosDeColeta.Model;
using PontosDeColeta.ViewModels;

namespace PontosDeColeta.Mappings
{
    public class PontoColetaProfile : Profile
    {
        public PontoColetaProfile()
        {
            CreateMap<PontoColeta, PontoColetaCreateVm>().ReverseMap();
            CreateMap<PontoColeta, PontoColetaDetalheVm>().ReverseMap();
            CreateMap<PontoColeta, PontoColetaListVm>().ReverseMap();
            CreateMap<PontoColeta, PontoColetaUpdateVm>().ReverseMap();
            CreateMap<PontoColeta, PontoColetaReadVm>().ReverseMap();
            CreateMap<PontoColetaCreateVm, PontoColetaReadVm>().ReverseMap();

        }
    }
}
