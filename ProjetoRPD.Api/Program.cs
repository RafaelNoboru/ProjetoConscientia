using ProjetoRPD.Api.Configuracoes;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

builder.Services.ConfigurarDependencias(connectionString);
builder.Services.ConfigurarJwt(builder.Configuration);
builder.Services.AddControllers();
builder.Services.AddCorsConfig();
builder.Services.ConfigurarLimiteRequisicoes();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.UseCors("PermitirBlazor");
app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();
app.UseHttpsRedirection();
app.MapControllers();

app.Run();
