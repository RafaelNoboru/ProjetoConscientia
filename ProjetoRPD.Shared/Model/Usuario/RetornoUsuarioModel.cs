using static ProjetoRPD.Shared.Model.Enums.EnumsSistema;

namespace ProjetoRPD.Shared.Model
{
    public class UsuarioRetornoModel
    {
        public int IdUsuario { get; set; }
        public string Nome { get; set; }
        public string Sobrenome { get; set; }
        public DateTime? DataNascimento { get; set; }
        public string Email { get; set; }
        public RoleUsuarioEnum Role { get; set; }
    }
}