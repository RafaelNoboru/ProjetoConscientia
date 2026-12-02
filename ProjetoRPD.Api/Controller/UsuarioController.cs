using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProjetoRPD.Api.Negocio;
using ProjetoRPD.Shared.Model.Usuario;
using static ProjetoRPD.Api.Servicos.ServicoToken;

namespace RpdApp.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsuarioController : ControllerBase
{
    private readonly BLUsuario _blUsuario;
    private readonly IConfiguration _configuration;
    public UsuarioController(BLUsuario blUsuario, IConfiguration configuration)
    {
        _blUsuario = blUsuario;
        _configuration = configuration;
    }

    [HttpPost]
    public async Task<IActionResult> CriarUsuario([FromBody] UsuarioModel usuario)
    {
        try
        {
            var novoUsuario = await _blUsuario.CriarUsuario(usuario);
            return Ok(new { mensagem = "Usuário criado com sucesso!", id = novoUsuario });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { erro = ex.Message });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { erro = "Erro interno no servidor.", detalhe = ex.Message });
        }
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] UsuarioLoginModel usuarioLogin)
    {
        try
        {
            var usuario = await _blUsuario.FazerLogin(usuarioLogin);
            if (usuario == null)
            {
                return Unauthorized(new { mensagem = "E-mail ou senha incorretos." });
            }
            string jwtKey = _configuration["Jwt:Key"];
            string jwtIssuer = _configuration["Jwt:Issuer"];
            string jwtAudience = _configuration["Jwt:Audience"];
            string token = TokenService.GerarToken(usuario, jwtKey, jwtIssuer, jwtAudience);

            return Ok(new
            {
                mensagem = "Login realizado com sucesso!",
                idUsuario = usuario.IdUsuario,
                nome = usuario.Nome,
                email = usuario.Email,
                role = usuario.Role.ToString(),
                token = token
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { erro = "Erro interno no servidor.", detalhe = ex.Message });
        }
    }

    [Authorize(Roles = "Psicologo")]
    [HttpPost("gerar-senha-provisoria")]
    public async Task<IActionResult> GerarSenhaProvisoria([FromBody] EsqueciSenhaModel esqueciSenha)
    {
        try
        {
            var senhaProvisoria = await _blUsuario.GerarSenhaProvisoria(esqueciSenha.Email);
            if (senhaProvisoria == null) return NotFound(new { erro = "Paciente não encontrado com este e-mail." });

            return Ok(new
            {
                mensagem = "Senha provisória gerada com sucesso! Envie esta senha para o paciente.",
                senhaGerada = senhaProvisoria
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { erro = "Erro interno.", detalhe = ex.Message });
        }
    }

    [Authorize]
    [HttpPut("alterar-senha")]
    public async Task<IActionResult> AlterarSenha([FromBody] AlterarSenhaModel alterarSenha)
    {
        try
        {
            await _blUsuario.AlterarSenha(alterarSenha);
            return Ok(new { mensagem = "Senha alterada com sucesso!" });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { erro = ex.Message });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { erro = "Erro interno.", detalhe = ex.Message });
        }
    }

    [HttpPut("{idUsuario}")]
    [Authorize(Roles = "Psicologo")]
    public async Task<IActionResult> EditarUsuario(int idUsuario, [FromBody] EditarUsuarioModel editarUsuario)
    {
        try
        {
            await _blUsuario.EditarUsuario(idUsuario, editarUsuario);
            return Ok(new { mensagem = "Usuário editado com sucesso!" });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { erro = "Erro ao editar usuário.", detalhe = ex.Message });
        }
    }

    [HttpDelete("{idUsuario}")]
    [Authorize(Roles = "Psicologo")] 
    public async Task<IActionResult> ExcluirUsuario(int idUsuario)
    {
        try
        {
            await _blUsuario.ExcluirUsuario(idUsuario);
            return Ok(new { mensagem = "Usuário excluído com sucesso!" });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { erro = "Erro ao excluir usuário.", detalhe = ex.Message });
        }
    }
    [HttpGet("pacientes")]
    [Authorize(Roles = "Psicologo")]
    public async Task<IActionResult> ObterTodosPacientes()
    {
        try
        {
            var pacientes = await _blUsuario.RetornarTodosUsuarios();
            return Ok(pacientes);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { erro = "Erro ao buscar pacientes.", detalhe = ex.Message });
        }
    }
}