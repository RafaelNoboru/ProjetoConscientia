using Microsoft.Data.SqlClient;
using ProjetoRPD.Api.Interface;
using ProjetoRPD.Api.Negocio;
using ProjetoRPD.Api.Repositorio;
using ProjetoRPD.Api.Servicos;
using System.Data;

namespace ProjetoRPD.Api.Configuracoes
{
    public static class InjecaoDependencia
    {
        public static IServiceCollection ConfigurarDependencias(this IServiceCollection services, string connectionString)
        {
            services.AddTransient<IDbConnection>(sp => new SqlConnection(connectionString));
            services.AddScoped<IUsuarioRepositorio, UsuarioRepositorio>();
            services.AddScoped<IRegistroRpdRepositorio, RegistroRpdRepositorio>();
            services.AddScoped<IDiarioAlimentarRepositorio, DiarioAlimentarRepositorio>();
            services.AddScoped<BLUsuario>();
            services.AddScoped<BLRegistroRpd>();
            services.AddScoped<BLDiarioAlimentar>();
            services.AddScoped<IRedefinicaoSenhaRepositorio, RedefinicaoSenhaRepositorio>();
            services.AddHttpClient<IServicoEmail, ServicoEmailBrevo>(c => c.Timeout = TimeSpan.FromSeconds(15));
            services.AddScoped<BLRedefinicaoSenha>();

            return services;
        }
    }
}
