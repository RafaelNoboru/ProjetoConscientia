namespace ProjetoRPD.Shared.Model.Usuario
{
    public class RedefinicaoSenhaModel
    {
        public int IdRedefinicao { get; set; }
        public int IdUsuario { get; set; }
        public string TokenHash { get; set; } = "";
        public DateTime DataExpiracao { get; set; }
        public DateTime? DataUso { get; set; }
    }
}
