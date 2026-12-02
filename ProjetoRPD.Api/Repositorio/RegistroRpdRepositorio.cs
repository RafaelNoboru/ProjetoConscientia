using Dapper;
using ProjetoRPD.Api.Interface;
using ProjetoRPD.Shared.Model;
using System.Data;
using System.Text;

namespace ProjetoRPD.Api.Repositorio
{
    public class RegistroRpdRepositorio : IRegistroRpdRepositorio
    {
        private readonly IDbConnection _conexaoBanco;
        public RegistroRpdRepositorio(IDbConnection conexaoBanco)
        {
            _conexaoBanco = conexaoBanco;
        }

        public async Task<int> CriarRegistroRpd(RegistroRpdModel registro)
        {
            var sb = new StringBuilder();

            sb.AppendLine("INSERT INTO RegistrosRpd (IdUsuario, DataRegistro, Situacao, Emocao, IntensidadeEmocao, PensamentoAutomatico, Comportamento, EvidenciasApoiam, EvidenciasContradizem, PensamentoAlternativo, IntensidadeReavaliacao, PrecisaAjudaConsulta)");
            sb.AppendLine("VALUES (@IdUsuario, @DataRegistro, @Situacao, @Emocao, @IntensidadeEmocao, @PensamentoAutomatico, @Comportamento, @EvidenciasApoiam, @EvidenciasContradizem, @PensamentoAlternativo, @IntensidadeReavaliacao, @PrecisaAjudaConsulta);");
            sb.AppendLine("SELECT CAST(SCOPE_IDENTITY() as int);");

            return await _conexaoBanco.QuerySingleAsync<int>(sb.ToString(), registro);
        }

        public async Task<IEnumerable<RegistroRpdModel>> BuscarRegistrosRpdPorUsuario(int idUsuario)
        {
            var sql = "SELECT * FROM RegistrosRpd WHERE IdUsuario = @IdUsuario";
            return await _conexaoBanco.QueryAsync<RegistroRpdModel>(sql, new { IdUsuario = idUsuario });
        }

        public async Task EditarRegistroRpd(RegistroRpdModel registro)
        {
            var sb = new StringBuilder();

            sb.AppendLine("UPDATE RegistrosRpd SET Situacao = @Situacao, Emocao = @Emocao, IntensidadeEmocao = @IntensidadeEmocao, PensamentoAutomatico = @PensamentoAutomatico, Comportamento = @Comportamento, EvidenciasApoiam = @EvidenciasApoiam, ");
            sb.AppendLine("EvidenciasContradizem = @EvidenciasContradizem, PensamentoAlternativo = @PensamentoAlternativo, IntensidadeReavaliacao = @IntensidadeReavaliacao, PrecisaAjudaConsulta = @PrecisaAjudaConsulta ");
            sb.AppendLine("WHERE IdRegistro = @IdRegistro AND IdUsuario = @IdUsuario");
            await _conexaoBanco.ExecuteAsync(sb.ToString(), registro);
        }

        public async Task ExcluirRegistroRpd(int idRegistro, int idUsuario)
        {
            string sql = "DELETE FROM RegistrosRpd WHERE IdRegistro = @IdRegistro AND IdUsuario = @IdUsuario";
            await _conexaoBanco.ExecuteAsync(sql, new { IdRegistro = idRegistro, IdUsuario = idUsuario });
        }
    }
}
