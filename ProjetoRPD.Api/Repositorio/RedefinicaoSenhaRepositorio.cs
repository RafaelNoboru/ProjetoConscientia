using Dapper;
using ProjetoRPD.Api.Interface;
using ProjetoRPD.Shared.Model.Usuario;
using System.Data;

namespace ProjetoRPD.Api.Repositorio
{
    public class RedefinicaoSenhaRepositorio : IRedefinicaoSenhaRepositorio
    {
        private readonly IDbConnection _conexaoBanco;

        public RedefinicaoSenhaRepositorio(IDbConnection conexaoBanco)
        {
            _conexaoBanco = conexaoBanco;
        }

        public async Task InvalidarPendentes(int idUsuario)
        {
            string sql = "UPDATE RedefinicoesSenha SET DataUso = SYSUTCDATETIME() WHERE IdUsuario = @IdUsuario AND DataUso IS NULL";
            await _conexaoBanco.ExecuteAsync(sql, new { IdUsuario = idUsuario });
        }

        public async Task Criar(int idUsuario, string tokenHash, DateTime dataExpiracaoUtc)
        {
            string sql = "INSERT INTO RedefinicoesSenha (IdUsuario, TokenHash, DataExpiracao) VALUES (@IdUsuario, @TokenHash, @DataExpiracao)";
            await _conexaoBanco.ExecuteAsync(sql, new { IdUsuario = idUsuario, TokenHash = tokenHash, DataExpiracao = dataExpiracaoUtc });
        }

        public async Task<RedefinicaoSenhaModel?> BuscarPorTokenHash(string tokenHash)
        {
            string sql = "SELECT IdRedefinicao, IdUsuario, TokenHash, DataExpiracao, DataUso FROM RedefinicoesSenha WHERE TokenHash = @TokenHash";
            return await _conexaoBanco.QueryFirstOrDefaultAsync<RedefinicaoSenhaModel>(sql, new { TokenHash = tokenHash });
        }

        public async Task<bool> MarcarComoUsado(int idRedefinicao)
        {
            string sql = "UPDATE RedefinicoesSenha SET DataUso = SYSUTCDATETIME() WHERE IdRedefinicao = @IdRedefinicao AND DataUso IS NULL";
            var linhas = await _conexaoBanco.ExecuteAsync(sql, new { IdRedefinicao = idRedefinicao });
            return linhas == 1;
        }

        public async Task AtualizarSenha(int idUsuario, string novaSenhaCriptografada)
        {
            string sql = "UPDATE Usuarios SET Senha = @Senha WHERE IdUsuario = @IdUsuario";
            await _conexaoBanco.ExecuteAsync(sql, new { Senha = novaSenhaCriptografada, IdUsuario = idUsuario });
        }
    }
}
