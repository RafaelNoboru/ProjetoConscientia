using ProjetoRPD.Shared.Model;
using ProjetoRPD.Shared.Model.Usuario;

namespace ProjetoRPD.Api.Interface
{
    public interface IUsuarioRepositorio
    {
        Task<int> CriarUsuario(UsuarioModel usuario);
        Task<UsuarioModel?> BuscarUsuarioPorEmail(string email);
        Task AtualizarSenha(string email, string novaSenhaCriptografada);
        Task EditarUsuario(int idUsuario, EditarUsuarioModel editarUsuario);
        Task ExcluirUsuario(int idUsuario);
        Task<IEnumerable<UsuarioRetornoModel>> RetornarTodosUsuarios();

    }
}
