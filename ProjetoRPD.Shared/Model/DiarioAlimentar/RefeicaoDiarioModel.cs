using static ProjetoRPD.Shared.Model.Enums.EnumsSistema;

namespace ProjetoRPD.Shared.Model.DiarioAlimentar
{
    public class RefeicaoDiarioModel
    {
        public int IdRefeicao { get; set; }
        public int IdDiario { get; set; }
        public TimeSpan Horario { get; set; }
        public string OQueComi { get; set; } = "";
        public int FomeInicio { get; set; }
        public int SaciedadeFim { get; set; }
        public EmocaoEnum Emocao { get; set; }
        public TipoFomeEnum TipoFome { get; set; }
        public string SentimentoApos { get; set; } = "";
    }
}
