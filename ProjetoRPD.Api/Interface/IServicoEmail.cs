namespace ProjetoRPD.Api.Interface
{
    public interface IServicoEmail
    {
        Task Enviar(string destinatario, string nomeDestinatario, string assunto, string corpoHtml, string corpoTexto);
    }
}
