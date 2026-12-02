using static ProjetoRPD.Shared.Model.Enums.EnumsSistema;

namespace ProjetoRPD.Shared.Model
{
    public class RegistroRpdModel
    {
        public int IdRegistro { get; set; }
        public int IdUsuario { get; set; }
        public DateTime DataRegistro { get; set; }
        public string Situacao { get; set; }
        public EmocaoEnum Emocao { get; set; }
        public int IntensidadeEmocao { get; set; } 
        public string PensamentoAutomatico { get; set; }
        public string Comportamento { get; set; }
        public string EvidenciasApoiam { get; set; }
        public string EvidenciasContradizem { get; set; }
        public string PensamentoAlternativo { get; set; }
        public int IntensidadeReavaliacao { get; set; }
        public bool PrecisaAjudaConsulta { get; set; }
    }
}