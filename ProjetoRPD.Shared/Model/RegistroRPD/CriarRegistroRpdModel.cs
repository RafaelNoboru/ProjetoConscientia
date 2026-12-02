using System.ComponentModel.DataAnnotations;
using static ProjetoRPD.Shared.Model.Enums.EnumsSistema;

namespace ProjetoRPD.Shared.Model.RegistroRPD
{
    public class CriarRegistroRpdModel
    {
        [Required(ErrorMessage = "O campo Situação é obrigatório.")]
        public string Situacao { get; set; }

        [Required]
        public EmocaoEnum Emocao { get; set; }

        [Required]
        public int IntensidadeEmocao { get; set; }

        [Required(ErrorMessage = "O campo Pensamento Automático é obrigatório.")]
        public string PensamentoAutomatico { get; set; }

        [Required(ErrorMessage = "O campo Comportamento é obrigatório.")]
        public string Comportamento { get; set; }

        [Required(ErrorMessage = "As evidências que apoiam são obrigatórias.")]
        public string EvidenciasApoiam { get; set; }

        [Required(ErrorMessage = "As evidências que contradizem são obrigatórias.")]
        public string EvidenciasContradizem { get; set; }

        [Required(ErrorMessage = "O pensamento alternativo é obrigatório.")]
        public string PensamentoAlternativo { get; set; }

        [Required]
        public int IntensidadeReavaliacao { get; set; }

        [Required]
        public bool PrecisaAjudaConsulta { get; set; }
    }
}
