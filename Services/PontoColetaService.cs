using AutoMapper;
using PontosDeColeta.Model;
using PontosDeColeta.Repositories;
using PontosDeColeta.ViewModels;

namespace PontosDeColeta.Services
{
    public class PontoColetaService : IPontoColetaService
    {

        private readonly IPontoColetaRepository _repository;

        private readonly IMapper _mapper;
        public PontoColetaService(IPontoColetaRepository repository,IMapper mapper)
        {
           _repository = repository;
           _mapper = mapper;
        }
        public async Task <PontoColeta> AdicionarAsync(PontoColetaCreateVm viewModel)
        {     
            var model = _mapper.Map<PontoColeta>(viewModel);
            await _repository.AdicionarAsync(model);
            return model;

        }

        public async Task AtualizarAsync(PontoColetaUpdateVm viewModel)
        {
            var model = _mapper.Map<PontoColeta>(viewModel);
            await _repository.AtualizarAsync(model);
        }

        public async Task<PontoColetaDetalheVm?> ObterPorIdAsync(int id)
        {
            var model = await _repository.ObterPorIdAsync(id);
            return _mapper.Map<PontoColetaDetalheVm>(model);  

        }

        public async Task<IEnumerable<PontoColetaListVm>> ObterTodosAsync(int page, int pageSize)
        {
            var lista = await _repository.ObterTodosAsync(page, pageSize);
            return _mapper.Map<IEnumerable<PontoColetaListVm>>(lista);
        }

        public async Task RemoverAsync(int id)
        {
           await _repository.RemoverAsync(id);

        }

       
    }
}
