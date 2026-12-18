using System.ComponentModel.DataAnnotations;
using ProjetoRPD.Shared.Model.Validacao;
using static ProjetoRPD.Shared.Model.Enums.EnumsSistema;

namespace ProjetoRPD.Shared.Model.DiarioAlimentar
{
    public class CriarDiarioAlimentarModel : IValidatableObject
    {
        public DateTime DataDiario { get; set; } = DateTime.Today;

        [Required(ErrorMessage = "Adicione pelo menos uma refeição.")]
        [MinLength(1, ErrorMessage = "Adicione pelo menos uma refeição.")]
        public List<CriarRefeicaoDiarioModel> Refeicoes { get; set; } = new();

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (DataDiario == default)
                yield return new ValidationResult("A data do diário é obrigatória.", new[] { nameof(DataDiario) });
            else if (DataDiario.Date > DateTime.Today)
                yield return new ValidationResult("Não é possível registrar um diário em data futura.", new[] { nameof(DataDiario) });
        }
    }

    public class CriarRefeicaoDiarioModel : IValidatableObject
    {
        [Required(ErrorMessage = "Informe o horário da refeição.")]
        public TimeSpan? Horario { get; set; }

        [Required(ErrorMessage = "Descreva o que você comeu.")]
        public string OQueComi { get; set; } = "";

        [Required(ErrorMessage = "Selecione a fome ao começar.")]
        [Range(1, 10, ErrorMessage = "A fome deve estar entre 1 e 10.")]
        public int? FomeInicio { get; set; }

        [Required(ErrorMessage = "Selecione a saciedade ao terminar.")]
        [Range(1, 10, ErrorMessage = "A saciedade deve estar entre 1 e 10.")]
        public int? SaciedadeFim { get; set; }

        [SelecaoEnumObrigatoria(typeof(EmocaoEnum), ErrorMessage = "Selecione como estava se sentindo.")]
        public List<EmocaoEnum> Emocoes { get; set; } = new();

        [SelecaoEnumObrigatoria(typeof(TipoFomeEnum), ErrorMessage = "Selecione o tipo de fome.")]
        public List<TipoFomeEnum> TiposFome { get; set; } = new();

        [Required(ErrorMessage = "Descreva como se sentiu após a refeição.")]
        public string SentimentoApos { get; set; } = "";

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (Horario.HasValue && (Horario < TimeSpan.Zero || Horario >= TimeSpan.FromDays(1)))
                yield return new ValidationResult("Horário inválido.", new[] { nameof(Horario) });
        }
    }
}
