using Dapper;
using ProjetoRPD.Api.Interface;
using ProjetoRPD.Shared.Model.DiarioAlimentar;
using System.Data;
using System.Text;
using static ProjetoRPD.Shared.Model.Enums.EnumsSistema;

namespace ProjetoRPD.Api.Repositorio
{
    public class DiarioAlimentarRepositorio : IDiarioAlimentarRepositorio
    {
        private readonly IDbConnection _conexaoBanco;
        public DiarioAlimentarRepositorio(IDbConnection conexaoBanco)
        {
            _conexaoBanco = conexaoBanco;
        }

        public async Task<int> CriarDiario(DiarioAlimentarModel diario)
        {
            var sb = new StringBuilder();

            sb.AppendLine("INSERT INTO DiariosAlimentares (IdUsuario, DataDiario, DataCriacao)");
            sb.AppendLine("VALUES (@IdUsuario, @DataDiario, @DataCriacao);");
            sb.AppendLine("SELECT CAST(SCOPE_IDENTITY() as int);");

            return await _conexaoBanco.QuerySingleAsync<int>(sb.ToString(), diario);
        }

        public async Task CriarRefeicoes(IEnumerable<RefeicaoDiarioModel> refeicoes)
        {
            var sb = new StringBuilder();

            sb.AppendLine("INSERT INTO RefeicoesDiario (IdDiario, Horario, OQueComi, FomeInicio, SaciedadeFim, SentimentoApos)");
            sb.AppendLine("VALUES (@IdDiario, @Horario, @OQueComi, @FomeInicio, @SaciedadeFim, @SentimentoApos);");
            sb.AppendLine("SELECT CAST(SCOPE_IDENTITY() as int);");
            var sqlRefeicao = sb.ToString();

            const string sqlEmocao = "INSERT INTO RefeicoesDiarioEmocoes (IdRefeicao, Emocao) VALUES (@IdRefeicao, @Emocao);";
            const string sqlTipoFome = "INSERT INTO RefeicoesDiarioTiposFome (IdRefeicao, TipoFome) VALUES (@IdRefeicao, @TipoFome);";

            foreach (var refeicao in refeicoes)
            {
                refeicao.IdRefeicao = await _conexaoBanco.QuerySingleAsync<int>(sqlRefeicao, new
                {
                    refeicao.IdDiario,
                    refeicao.Horario,
                    refeicao.OQueComi,
                    refeicao.FomeInicio,
                    refeicao.SaciedadeFim,
                    refeicao.SentimentoApos
                });

                await _conexaoBanco.ExecuteAsync(sqlEmocao, refeicao.Emocoes.Distinct().Select(e => new { refeicao.IdRefeicao, Emocao = (int)e }));
                await _conexaoBanco.ExecuteAsync(sqlTipoFome, refeicao.TiposFome.Distinct().Select(t => new { refeicao.IdRefeicao, TipoFome = (int)t }));
            }
        }

        public async Task<IEnumerable<DiarioAlimentarModel>> BuscarDiariosPorUsuario(int idUsuario)
        {
            var sql = "SELECT * FROM DiariosAlimentares WHERE IdUsuario = @IdUsuario";
            return await _conexaoBanco.QueryAsync<DiarioAlimentarModel>(sql, new { IdUsuario = idUsuario });
        }

        public async Task<DiarioAlimentarModel?> BuscarDiarioPorId(int idDiario, int idUsuario)
        {
            var sql = "SELECT * FROM DiariosAlimentares WHERE IdDiario = @IdDiario AND IdUsuario = @IdUsuario";
            return await _conexaoBanco.QueryFirstOrDefaultAsync<DiarioAlimentarModel>(sql, new { IdDiario = idDiario, IdUsuario = idUsuario });
        }

        public async Task<IEnumerable<RefeicaoDiarioModel>> BuscarRefeicoesPorUsuario(int idUsuario)
        {
            var sb = new StringBuilder();

            sb.AppendLine("SELECT R.* FROM RefeicoesDiario R");
            sb.AppendLine("INNER JOIN DiariosAlimentares D ON D.IdDiario = R.IdDiario");
            sb.AppendLine("WHERE D.IdUsuario = @IdUsuario");
            sb.AppendLine("ORDER BY R.Horario");

            var parametros = new { IdUsuario = idUsuario };
            var refeicoes = (await _conexaoBanco.QueryAsync<RefeicaoDiarioModel>(sb.ToString(), parametros)).ToList();
            if (!refeicoes.Any()) return refeicoes;

            var sqlEmocoes = new StringBuilder();
            sqlEmocoes.AppendLine("SELECT E.IdRefeicao, E.Emocao AS Valor FROM RefeicoesDiarioEmocoes E");
            sqlEmocoes.AppendLine("INNER JOIN RefeicoesDiario R ON R.IdRefeicao = E.IdRefeicao");
            sqlEmocoes.AppendLine("INNER JOIN DiariosAlimentares D ON D.IdDiario = R.IdDiario");
            sqlEmocoes.AppendLine("WHERE D.IdUsuario = @IdUsuario");
            sqlEmocoes.AppendLine("ORDER BY E.Emocao");

            var sqlTiposFome = new StringBuilder();
            sqlTiposFome.AppendLine("SELECT T.IdRefeicao, T.TipoFome AS Valor FROM RefeicoesDiarioTiposFome T");
            sqlTiposFome.AppendLine("INNER JOIN RefeicoesDiario R ON R.IdRefeicao = T.IdRefeicao");
            sqlTiposFome.AppendLine("INNER JOIN DiariosAlimentares D ON D.IdDiario = R.IdDiario");
            sqlTiposFome.AppendLine("WHERE D.IdUsuario = @IdUsuario");
            sqlTiposFome.AppendLine("ORDER BY T.TipoFome");

            var emocoes = (await _conexaoBanco.QueryAsync<SelecaoRefeicao>(sqlEmocoes.ToString(), parametros)).ToLookup(s => s.IdRefeicao);
            var tiposFome = (await _conexaoBanco.QueryAsync<SelecaoRefeicao>(sqlTiposFome.ToString(), parametros)).ToLookup(s => s.IdRefeicao);

            foreach (var refeicao in refeicoes)
            {
                refeicao.Emocoes = emocoes[refeicao.IdRefeicao].Select(s => (EmocaoEnum)s.Valor).ToList();
                refeicao.TiposFome = tiposFome[refeicao.IdRefeicao].Select(s => (TipoFomeEnum)s.Valor).ToList();
            }

            return refeicoes;
        }

        private class SelecaoRefeicao
        {
            public int IdRefeicao { get; set; }
            public int Valor { get; set; }
        }

        public async Task<bool> ExisteDiarioNaData(int idUsuario, DateTime dataDiario, int? ignorarIdDiario = null)
        {
            var sb = new StringBuilder();

            sb.AppendLine("SELECT COUNT(1) FROM DiariosAlimentares");
            sb.AppendLine("WHERE IdUsuario = @IdUsuario AND DataDiario = @DataDiario");
            sb.AppendLine("AND (@IgnorarIdDiario IS NULL OR IdDiario <> @IgnorarIdDiario)");

            var total = await _conexaoBanco.ExecuteScalarAsync<int>(sb.ToString(), new { IdUsuario = idUsuario, DataDiario = dataDiario.Date, IgnorarIdDiario = ignorarIdDiario });
            return total > 0;
        }

        public async Task EditarDiario(DiarioAlimentarModel diario)
        {
            var sql = "UPDATE DiariosAlimentares SET DataDiario = @DataDiario WHERE IdDiario = @IdDiario AND IdUsuario = @IdUsuario";
            await _conexaoBanco.ExecuteAsync(sql, diario);
        }

        public async Task ExcluirRefeicoesDoDiario(int idDiario)
        {
            var sql = "DELETE FROM RefeicoesDiario WHERE IdDiario = @IdDiario";
            await _conexaoBanco.ExecuteAsync(sql, new { IdDiario = idDiario });
        }

        public async Task ExcluirDiario(int idDiario, int idUsuario)
        {
            string sql = "DELETE FROM DiariosAlimentares WHERE IdDiario = @IdDiario AND IdUsuario = @IdUsuario";
            await _conexaoBanco.ExecuteAsync(sql, new { IdDiario = idDiario, IdUsuario = idUsuario });
        }
    }
}
