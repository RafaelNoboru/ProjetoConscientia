using System.Collections;
using System.ComponentModel.DataAnnotations;

namespace ProjetoRPD.Shared.Model.Validacao
{
    /// <summary>
    /// Valida uma lista de valores de enum: exige ao menos um item e que todos existam no enum informado.
    /// </summary>
    [AttributeUsage(AttributeTargets.Property)]
    public class SelecaoEnumObrigatoriaAttribute : ValidationAttribute
    {
        private readonly Type _tipoEnum;

        public SelecaoEnumObrigatoriaAttribute(Type tipoEnum)
        {
            if (!tipoEnum.IsEnum)
                throw new ArgumentException("O tipo informado deve ser um enum.", nameof(tipoEnum));

            _tipoEnum = tipoEnum;
        }

        public override bool IsValid(object? value)
        {
            if (value is not IEnumerable valores)
                return false;

            var possuiItem = false;
            foreach (var valor in valores)
            {
                if (valor == null || !Enum.IsDefined(_tipoEnum, valor))
                    return false;

                possuiItem = true;
            }

            return possuiItem;
        }
    }
}
