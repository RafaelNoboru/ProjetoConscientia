using Dapper;
using ProjetoRPD.Api.Interface;
using ProjetoRPD.Shared.Model;
using ProjetoRPD.Shared.Model.Usuario;
using System.Data;
using System.Text;
using static ProjetoRPD.Shared.Model.Enums.EnumsSistema;

namespace ProjetoRPD.Api.Repositorio
{
    public class UsuarioRepositorio : IUsuarioRepositorio
    {
        private readonly IDbConnection _conexaoBanco;

        public UsuarioRepositorio(IDbConnection conexaoBanco)
        {
            _conexaoBanco = conexaoBanco;
        }

        public async Task<int> CriarUsuario(UsuarioModel usuario)
        {
            var sb = new StringBuilder();

            sb.AppendLine("INSERT INTO Usuarios (Nome, Sobrenome, DataNascimento, Email, Senha, DataCriacao)");
            sb.AppendLine("VALUES (@Nome, @Sobrenome, @DataNascimento, @Email, @Senha, @DataCriacao);");
            sb.AppendLine("SELECT CAST(SCOPE_IDENTITY() as int);");

            return await _conexaoBanco.QuerySingleAsync<int>(sb.ToString(), usuario);
        }
        public async Task<UsuarioModel?> BuscarUsuarioPorEmail(string email)
        {
            string sql = "SELECT * FROM Usuarios WHERE Email = @Email";
            return await _conexaoBanco.QueryFirstOrDefaultAsync<UsuarioModel>(sql, new { Email = email });
        }
        public async Task AtualizarSenha(string email, string novaSenhaCriptografada)
        {
            string sql = "UPDATE Usuarios SET Senha = @Senha WHERE Email = @Email";
            await _conexaoBanco.ExecuteAsync(sql, new { Senha = novaSenhaCriptografada, Email = email });
        }

        public async Task EditarUsuario(int idUsuario, EditarUsuarioModel editarUsuario)
        {
            var sb = new StringBuilder();

            sb.AppendLine("UPDATE Usuarios SET Nome = @Nome, Sobrenome = @Sobrenome, DataNascimento = @DataNascimento, Email = @Email ");
            sb.AppendLine("WHERE IdUsuario = @IdUsuario");
            await _conexaoBanco.ExecuteAsync(sb.ToString(), new { Nome = editarUsuario.Nome, Sobrenome = editarUsuario.Sobrenome, DataNascimento = editarUsuario.DataNascimento, Email = editarUsuario.Email, IdUsuario = idUsuario });
        }
        public async Task ExcluirUsuario(int idUsuario)
        {
            string sql = "DELETE FROM Usuarios WHERE IdUsuario = @IdUsuario";
            await _conexaoBanco.ExecuteAsync(sql, new { IdUsuario = idUsuario });
        }
        public async Task<IEnumerable<UsuarioRetornoModel>> RetornarTodosUsuarios()
        {
            string sql = "SELECT IdUsuario, Nome, Sobrenome, DataNascimento, Email, Role FROM Usuarios WHERE Role = @RolePaciente";
            return await _conexaoBanco.QueryAsync<UsuarioRetornoModel>(sql, new { RolePaciente = RoleUsuarioEnum.Paciente });
        }
    }
}

