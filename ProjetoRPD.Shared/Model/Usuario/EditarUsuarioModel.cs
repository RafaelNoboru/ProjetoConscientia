using System.ComponentModel.DataAnnotations;

namespace ProjetoRPD.Shared.Model.Usuario
{
    public class EditarUsuarioModel
    {
        [Required(ErrorMessage = "O nome é obrigatório.")]
        public string Nome { get; set; }

        [Required(ErrorMessage = "O sobrenome é obrigatório.")]
        public string Sobrenome { get; set; }

        public DateTime? DataNascimento { get; set; } 

        [Required(ErrorMessage = "O e-mail é obrigatório.")]
        [EmailAddress(ErrorMessage = "Formato de e-mail inválido.")]
        public string Email { get; set; }
    }
}
