using ProjetoRPD.Api.Interface;
using ProjetoRPD.Shared.Model.Usuario;
using System.Buffers.Text;
using System.Net;
using System.Security.Cryptography;
using System.Text;

namespace ProjetoRPD.Api.Negocio
{
    public class BLRedefinicaoSenha
    {
        public static readonly TimeSpan Validade = TimeSpan.FromHours(1);
        public const string MensagemLinkInvalido = "Este link de redefinição é inválido ou expirou. Solicite um novo.";

        private readonly IUsuarioRepositorio _usuarioRepositorio;
        private readonly IRedefinicaoSenhaRepositorio _redefinicaoRepositorio;
        private readonly IServicoEmail _servicoEmail;
        private readonly IConfiguration _configuration;

        public BLRedefinicaoSenha(IUsuarioRepositorio usuarioRepositorio, IRedefinicaoSenhaRepositorio redefinicaoRepositorio, IServicoEmail servicoEmail, IConfiguration configuration)
        {
            _usuarioRepositorio = usuarioRepositorio;
            _redefinicaoRepositorio = redefinicaoRepositorio;
            _servicoEmail = servicoEmail;
            _configuration = configuration;
        }

        public async Task SolicitarRedefinicao(string? email)
        {
            if (string.IsNullOrWhiteSpace(email)) return;

            var usuario = await _usuarioRepositorio.BuscarUsuarioPorEmail(email.Trim());
            if (usuario == null) return;

            var urlFrontend = _configuration["App:UrlFrontend"];
            if (string.IsNullOrWhiteSpace(urlFrontend))
                throw new InvalidOperationException("App:UrlFrontend não configurada.");

            var token = GerarToken();
            await _redefinicaoRepositorio.InvalidarPendentes(usuario.IdUsuario);
            await _redefinicaoRepositorio.Criar(usuario.IdUsuario, CalcularHash(token), DateTime.UtcNow.Add(Validade));

            var link = $"{urlFrontend.TrimEnd('/')}/redefinir-senha?token={token}";
            var nome = string.IsNullOrWhiteSpace(usuario.Nome) ? "Olá" : $"Olá, {usuario.Nome}";

            await _servicoEmail.Enviar(
                usuario.Email,
                usuario.Nome ?? "",
                "Redefinição de senha - Conscientia",
                MontarHtml(nome, link),
                $"{nome}!\n\nRecebemos um pedido para redefinir a senha da sua conta no Conscientia.\n\nPara criar uma nova senha, acesse o link abaixo (válido por 1 hora):\n{link}\n\nSe você não fez esse pedido, ignore este e-mail. Sua senha atual continua a mesma.");
        }

        public async Task RedefinirSenha(RedefinirSenhaModel model)
        {
            if (string.IsNullOrWhiteSpace(model.Token)) throw new ArgumentException(MensagemLinkInvalido);
            if (string.IsNullOrWhiteSpace(model.NovaSenha) || model.NovaSenha.Length < 8) throw new ArgumentException("A nova senha precisa conter no mínimo 8 caracteres.");
            if (model.NovaSenha != model.ConfirmarSenha) throw new ArgumentException("As senhas não conferem.");

            var redefinicao = await _redefinicaoRepositorio.BuscarPorTokenHash(CalcularHash(model.Token.Trim()));
            if (redefinicao == null || redefinicao.DataUso != null || redefinicao.DataExpiracao <= DateTime.UtcNow)
                throw new ArgumentException(MensagemLinkInvalido);

            if (!await _redefinicaoRepositorio.MarcarComoUsado(redefinicao.IdRedefinicao))
                throw new ArgumentException(MensagemLinkInvalido);

            await _redefinicaoRepositorio.AtualizarSenha(redefinicao.IdUsuario, BCrypt.Net.BCrypt.HashPassword(model.NovaSenha));
            await _redefinicaoRepositorio.InvalidarPendentes(redefinicao.IdUsuario);
        }

        public static string GerarToken() => Base64Url.EncodeToString(RandomNumberGenerator.GetBytes(32));

        public static string CalcularHash(string token) => Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(token)));

        private static string MontarHtml(string saudacao, string link)
        {
            var s = WebUtility.HtmlEncode(saudacao);
            var l = WebUtility.HtmlEncode(link);
            return $"""
                <!doctype html>
                <html lang="pt-BR">
                <body style="margin:0;padding:0;background:#e4ece6;font-family:Arial,Helvetica,sans-serif;color:#2f3a35;">
                  <table role="presentation" width="100%" cellpadding="0" cellspacing="0" style="background:#e4ece6;padding:24px 12px;">
                    <tr><td align="center">
                      <table role="presentation" width="100%" cellpadding="0" cellspacing="0" style="max-width:480px;background:#ffffff;border-radius:16px;padding:32px 28px;">
                        <tr><td style="font-size:22px;font-weight:bold;color:#6f8f7a;padding-bottom:20px;">Conscientia</td></tr>
                        <tr><td style="font-size:16px;line-height:1.5;padding-bottom:12px;">{s}!</td></tr>
                        <tr><td style="font-size:16px;line-height:1.5;padding-bottom:24px;">Recebemos um pedido para redefinir a senha da sua conta. Toque no botão abaixo para criar uma nova senha.</td></tr>
                        <tr><td align="center" style="padding-bottom:24px;">
                          <a href="{l}" style="display:inline-block;background:#6f8f7a;color:#ffffff;text-decoration:none;font-weight:bold;font-size:16px;padding:14px 28px;border-radius:12px;">Criar nova senha</a>
                        </td></tr>
                        <tr><td style="font-size:14px;line-height:1.5;color:#5c6660;padding-bottom:16px;">O link vale por <strong>1 hora</strong> e só pode ser usado uma vez.</td></tr>
                        <tr><td style="font-size:14px;line-height:1.5;color:#5c6660;padding-bottom:16px;">Se você não fez esse pedido, pode ignorar este e-mail. Sua senha atual continua a mesma.</td></tr>
                        <tr><td style="font-size:12px;line-height:1.5;color:#7a857e;word-break:break-all;">Se o botão não funcionar, copie e cole este endereço no navegador:<br>{l}</td></tr>
                      </table>
                    </td></tr>
                  </table>
                </body>
                </html>
                """;
        }
    }
}
