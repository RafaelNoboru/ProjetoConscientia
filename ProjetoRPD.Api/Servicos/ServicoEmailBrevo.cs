using ProjetoRPD.Api.Interface;
using System.Net.Http.Json;

namespace ProjetoRPD.Api.Servicos
{
    public class ConfiguracaoEmail
    {
        public string ApiKey { get; set; } = "";
        public string Remetente { get; set; } = "";
        public string NomeRemetente { get; set; } = "Conscientia";
    }

    public class ServicoEmailBrevo : IServicoEmail
    {
        private const string UrlApi = "https://api.brevo.com/v3/smtp/email";

        private readonly HttpClient _http;
        private readonly ConfiguracaoEmail _config;
        private readonly ILogger<ServicoEmailBrevo> _logger;
        private readonly IHostEnvironment _ambiente;

        public ServicoEmailBrevo(HttpClient http, IConfiguration configuration, ILogger<ServicoEmailBrevo> logger, IHostEnvironment ambiente)
        {
            _http = http;
            _config = configuration.GetSection("Email").Get<ConfiguracaoEmail>() ?? new ConfiguracaoEmail();
            _logger = logger;
            _ambiente = ambiente;
        }

        public async Task Enviar(string destinatario, string nomeDestinatario, string assunto, string corpoHtml, string corpoTexto)
        {
            if (string.IsNullOrWhiteSpace(_config.ApiKey))
            {
                if (_ambiente.IsDevelopment())
                {
                    _logger.LogWarning("Email:ApiKey não configurada. E-mail para {Destinatario} não enviado. Conteúdo:\n{Corpo}", destinatario, corpoTexto);
                    return;
                }
                throw new InvalidOperationException("Email:ApiKey não configurada.");
            }

            if (string.IsNullOrWhiteSpace(_config.Remetente))
                throw new InvalidOperationException("Email:Remetente não configurado.");

            var corpo = new
            {
                sender = new { name = _config.NomeRemetente, email = _config.Remetente },
                to = new[] { new { email = destinatario, name = string.IsNullOrWhiteSpace(nomeDestinatario) ? destinatario : nomeDestinatario } },
                subject = assunto,
                htmlContent = corpoHtml,
                textContent = corpoTexto
            };

            using var requisicao = new HttpRequestMessage(HttpMethod.Post, UrlApi) { Content = JsonContent.Create(corpo) };
            requisicao.Headers.Add("api-key", _config.ApiKey);
            requisicao.Headers.Add("accept", "application/json");

            using var resposta = await _http.SendAsync(requisicao);
            if (!resposta.IsSuccessStatusCode)
            {
                var detalhe = await resposta.Content.ReadAsStringAsync();
                throw new InvalidOperationException($"Brevo recusou o envio ({(int)resposta.StatusCode}): {detalhe}");
            }
        }
    }
}
