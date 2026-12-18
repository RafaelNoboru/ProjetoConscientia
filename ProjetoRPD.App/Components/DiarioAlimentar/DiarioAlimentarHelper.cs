using ProjetoRPD.Shared.Model.DiarioAlimentar;

namespace ProjetoRPD.App.Components.DiarioAlimentar
{
    public static class DiarioAlimentarHelper
    {
        public static readonly string[] LetrasSemana = { "D", "S", "T", "Q", "Q", "S", "S" };
        public static readonly string[] NomesSemana = { "Domingo", "Segunda-feira", "Terça-feira", "Quarta-feira", "Quinta-feira", "Sexta-feira", "Sábado" };

        public static readonly (int Valor, string Descricao, string Cor, string CorTexto)[] EscalaFome =
        {
            (1,  "Morto de fome / fraqueza / com tontura",                                           "#e8213f", "#fff"),
            (2,  "Com muita fome, irritabilidade, baixa energia, com o estômago fazendo barulhos",   "#f07a3c", "#fff"),
            (3,  "Com bastante fome, estômago começando a fazer barulhos",                           "#d3dc5c", "#3d3a1c"),
            (4,  "Começando a ficar com fome",                                                       "#c3d867", "#33401c"),
            (5,  "Satisfeito. Nem com fome nem cheio",                                               "#a9cf68", "#2a401c"),
            (6,  "Um pouco cheio, mas de forma agradável",                                           "#c6d86b", "#33401c"),
            (7,  "Um pouco desconfortável",                                                          "#fbbb58", "#4a3210"),
            (8,  "Cheio, estufado",                                                                  "#f8914a", "#fff"),
            (9,  "Muito desconfortável, dor abdominal ou de estômago",                               "#ee4a3d", "#fff"),
            (10, "Muito cheio, se sentindo mal / doente",                                            "#e8213f", "#fff")
        };

        private static (int Valor, string Descricao, string Cor, string CorTexto) ItemEscala(int valor) =>
            EscalaFome[Math.Clamp(valor, 1, 10) - 1];

        public static string DescricaoEscala(int? valor) => valor.HasValue ? ItemEscala(valor.Value).Descricao : "";
        public static string CorEscala(int? valor) => valor.HasValue ? ItemEscala(valor.Value).Cor : "#e9e2d8";
        public static string CorTextoEscala(int? valor) => valor.HasValue ? ItemEscala(valor.Value).CorTexto : "#a8968c";

        public static string FormatarHora(TimeSpan horario) => horario.ToString(@"hh\:mm");
        public static string FormatarHora(TimeSpan? horario) => horario.HasValue ? FormatarHora(horario.Value) : "";

        public static CriarRefeicaoDiarioModel NovaRefeicao() => new()
        {
            FomeInicio = 5,
            SaciedadeFim = 5
        };

        public static CriarDiarioAlimentarModel ParaEdicao(DiarioAlimentarModel diario) => new()
        {
            DataDiario = diario.DataDiario,
            Refeicoes = diario.Refeicoes.OrderBy(r => r.Horario).Select(r => new CriarRefeicaoDiarioModel
            {
                Horario = r.Horario,
                OQueComi = r.OQueComi,
                FomeInicio = r.FomeInicio,
                SaciedadeFim = r.SaciedadeFim,
                Emocoes = r.Emocoes.ToList(),
                TiposFome = r.TiposFome.ToList(),
                SentimentoApos = r.SentimentoApos
            }).ToList()
        };

        public static string? Validar(CriarDiarioAlimentarModel model)
        {
            if (model.DataDiario == default) return "Informe a data do diário.";
            if (model.DataDiario.Date > DateTime.Today) return "Não é possível registrar um diário em data futura.";
            if (!model.Refeicoes.Any()) return "Adicione pelo menos uma refeição.";

            for (int i = 0; i < model.Refeicoes.Count; i++)
            {
                var r = model.Refeicoes[i];
                var linha = $"Refeição {i + 1}";
                if (!r.Horario.HasValue) return $"{linha}: informe o horário.";
                if (string.IsNullOrWhiteSpace(r.OQueComi)) return $"{linha}: descreva o que você comeu.";
                if (!r.FomeInicio.HasValue) return $"{linha}: selecione a fome ao começar.";
                if (!r.SaciedadeFim.HasValue) return $"{linha}: selecione a saciedade ao terminar.";
                if (!r.Emocoes.Any()) return $"{linha}: selecione como estava se sentindo.";
                if (!r.TiposFome.Any()) return $"{linha}: selecione o tipo de fome.";
                if (string.IsNullOrWhiteSpace(r.SentimentoApos)) return $"{linha}: descreva como se sentiu após a refeição.";
            }
            return null;
        }
    }
}
