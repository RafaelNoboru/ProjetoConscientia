using ProjetoRPD.Api.Interface;
using ProjetoRPD.Shared.Model;
using ProjetoRPD.Shared.Model.Enums;
using ProjetoRPD.Shared.Model.Usuario;
using System.Runtime.CompilerServices;

namespace ProjetoRPD.Api.Negocio
{
    public class BLUsuario
    {
        private IUsuarioRepositorio _usuarioRepositorio;
        public BLUsuario(IUsuarioRepositorio usuarioRepositorio)
        {
            _usuarioRepositorio = usuarioRepositorio;
        }

        public async Task<int> CriarUsuario(UsuarioModel usuario)
        {
            if (string.IsNullOrWhiteSpace(usuario.Email)) throw new ArgumentException("O e-mail é obrigatório.");
            if (string.IsNullOrWhiteSpace(usuario.Senha) || usuario.Senha.Length < 8) throw new ArgumentException("A senha deve ter pelo menos 8 caracteres.");
            usuario.Senha = BCrypt.Net.BCrypt.HashPassword(usuario.Senha);
            usuario.Role = EnumsSistema.RoleUsuarioEnum.Paciente;
            usuario.DataCriacao = DateTime.Now;

            return await _usuarioRepositorio.CriarUsuario(usuario);
        }
        public async Task<UsuarioModel?> FazerLogin(UsuarioLoginModel usuarioLogin)
        {
            var usuario = await _usuarioRepositorio.BuscarUsuarioPorEmail(usuarioLogin.Email);
            if (usuario == null) return null;

            bool senhaCorreta = BCrypt.Net.BCrypt.Verify(usuarioLogin.Senha, usuario.Senha);
            if (!senhaCorreta) return null;

            return usuario;

        }
        public async Task<string?> GerarSenhaProvisoria(string email)
        {
            var usuario = await _usuarioRepositorio.BuscarUsuarioPorEmail(email);
            if (usuario == null) return null;

            string novaSenha = "rpd-" + Guid.NewGuid().ToString().Substring(0, 8);
            string novaSenhaCriptografada = BCrypt.Net.BCrypt.HashPassword(novaSenha);

            await _usuarioRepositorio.AtualizarSenha(email, novaSenhaCriptografada);

            return novaSenha;

        }
        public async Task AlterarSenha(AlterarSenhaModel alterarSenha)
        {
            var usuario = await _usuarioRepositorio.BuscarUsuarioPorEmail(alterarSenha.Email);

            if (usuario == null) { throw new ArgumentException("Usuário não encontrado."); }

            bool senhaCorreta = BCrypt.Net.BCrypt.Verify(alterarSenha.SenhaAtual, usuario.Senha);
            if (!senhaCorreta) { throw new ArgumentException("A senha atual informada está incorreta."); }

            if (string.IsNullOrWhiteSpace(alterarSenha.NovaSenha) || alterarSenha.NovaSenha.Length < 8) { throw new ArgumentException("A nova senha precisa conter no mínimo 8 caracteres."); }

            string novaSenhaCriptografada = BCrypt.Net.BCrypt.HashPassword(alterarSenha.NovaSenha);
            await _usuarioRepositorio.AtualizarSenha(alterarSenha.Email, novaSenhaCriptografada);
        }
        public async Task EditarUsuario(int idUsuario, EditarUsuarioModel editarUsuario)
        {
            await _usuarioRepositorio.EditarUsuario(idUsuario, editarUsuario);
        }
        public async Task ExcluirUsuario(int idUsuario)
        {
            await _usuarioRepositorio.ExcluirUsuario(idUsuario);
        }
        public async Task<IEnumerable<UsuarioRetornoModel>> RetornarTodosUsuarios()
        {
            return await _usuarioRepositorio.RetornarTodosUsuarios();
        }
    }
}