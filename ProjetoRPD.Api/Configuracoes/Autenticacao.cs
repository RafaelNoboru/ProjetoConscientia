using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;

namespace ProjetoRPD.Api.Configuracoes
{
    public static class Autenticacao
    {
        public static IServiceCollection ConfigurarJwt(this IServiceCollection services, IConfiguration configuration)
        {
            var chave = configuration["Jwt:Key"];
            if (string.IsNullOrWhiteSpace(chave))
                throw new InvalidOperationException(
                    "Jwt:Key não configurada. Em desenvolvimento use 'dotnet user-secrets set \"Jwt:Key\" \"<chave>\"' no projeto ProjetoRPD.Api; em produção, defina no appsettings.Production.json.");

            var jwtKey = Encoding.ASCII.GetBytes(chave);

            services.AddAuthentication(x =>
            {
                x.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                x.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            }).AddJwtBearer(x =>
            {
                x.RequireHttpsMetadata = false;
                x.SaveToken = true;
                x.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(jwtKey),
                    ValidateIssuer = true,
                    ValidIssuer = configuration["Jwt:Issuer"],
                    ValidateAudience = true,
                    ValidAudience = configuration["Jwt:Audience"]
                };
            });

            return services;
        }
    }
}
