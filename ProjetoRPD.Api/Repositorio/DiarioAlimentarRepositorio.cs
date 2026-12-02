using Dapper;
using ProjetoRPD.Api.Interface;
using ProjetoRPD.Shared.Model.DiarioAlimentar;
using System.Data;
using System.Text;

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

            sb.AppendLine("INSERT INTO RefeicoesDiario (IdDiario, Horario, OQueComi, FomeInicio, SaciedadeFim, Emocao, TipoFome, SentimentoApos)");
            sb.AppendLine("VALUES (@IdDiario, @Horario, @OQueComi, @FomeInicio, @SaciedadeFim, @Emocao, @TipoFome, @SentimentoApos);");

            await _conexaoBanco.ExecuteAsync(sb.ToString(), refeicoes);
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

            return await _conexaoBanco.QueryAsync<RefeicaoDiarioModel>(sb.ToString(), new { IdUsuario = idUsuario });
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
