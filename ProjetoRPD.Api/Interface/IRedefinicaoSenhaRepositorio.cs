using ProjetoRPD.Shared.Model.Usuario;

namespace ProjetoRPD.Api.Interface
{
    public interface IRedefinicaoSenhaRepositorio
    {
        Task InvalidarPendentes(int idUsuario);
        Task Criar(int idUsuario, string tokenHash, DateTime dataExpiracaoUtc);
        Task<RedefinicaoSenhaModel?> BuscarPorTokenHash(string tokenHash);
        Task<bool> MarcarComoUsado(int idRedefinicao);
        Task AtualizarSenha(int idUsuario, string novaSenhaCriptografada);
    }
}
