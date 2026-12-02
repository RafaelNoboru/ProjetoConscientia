using System.ComponentModel.DataAnnotations;
using ProjetoRPD.Shared.Model.RegistroRPD;
using static ProjetoRPD.Shared.Model.Enums.EnumsSistema;

namespace ProjetoRPD.Shared.Model.Usuario
{
    public class UsuarioModel
    {
        public int IdUsuario { get; set; }
        [Required(ErrorMessage = "O Nome é de preenchimento obrigatório.")]
        public string Nome { get; set; }

        [Required(ErrorMessage = "O Sobrenome é de preenchimento obrigatório.")]
        public string Sobrenome { get; set; }
        public DateTime? DataNascimento { get; set; }
        [Required(ErrorMessage = "O E-mail é de preenchimento obrigatório.")]
        [EmailAddress(ErrorMessage = "Digite um endereço de e-mail válido.")]
        public string Email { get; set; }
        [Required(ErrorMessage = "A Senha é de preenchimento obrigatório.")]
        [MinLength(8, ErrorMessage = "A senha deve ter no mínimo 8 caracteres.")]
        public string Senha { get; set; }
        public DateTime DataCriacao { get; set; } = DateTime.Now;
        public RoleUsuarioEnum Role { get; set; }
        public ICollection<RegistroRpdModel>? RegistrosRpd { get; set; }
    }
}
