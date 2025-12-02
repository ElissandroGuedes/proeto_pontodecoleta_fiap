namespace PontosDeColeta.ViewModels
{
    public class PontoColetaDetalheVm
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public string Endereco { get; set; }
        public string Cidade { get; set; }
        public string Bairro { get; set; }
        public string Estado { get; set; }
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public string HorarioDeFuncionamento { get; set; }
        public bool Ativo { get; set; }
    }
}
