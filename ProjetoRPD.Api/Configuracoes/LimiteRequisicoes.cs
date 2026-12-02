using System.Threading.RateLimiting;

namespace ProjetoRPD.Api.Configuracoes
{
    public static class LimiteRequisicoes
    {
        public static IServiceCollection ConfigurarLimiteRequisicoes(this IServiceCollection services)
        {
            services.AddRateLimiter(opcoes =>
            {
                opcoes.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
                opcoes.AddPolicy("redefinicao-senha", contexto =>
                    RateLimitPartition.GetFixedWindowLimiter(
                        contexto.Connection.RemoteIpAddress?.ToString() ?? "desconhecido",
                        _ => new FixedWindowRateLimiterOptions
                        {
                            PermitLimit = 5,
                            Window = TimeSpan.FromMinutes(15),
                            QueueLimit = 0
                        }));
            });

            return services;
        }
    }
}
