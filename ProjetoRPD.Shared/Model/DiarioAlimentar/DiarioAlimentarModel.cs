namespace ProjetoRPD.Shared.Model.DiarioAlimentar
{
    public class DiarioAlimentarModel
    {
        public int IdDiario { get; set; }
        public int IdUsuario { get; set; }
        public DateTime DataDiario { get; set; }
        public DateTime DataCriacao { get; set; }
        public List<RefeicaoDiarioModel> Refeicoes { get; set; } = new();
    }
}
