using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProjetoRPD.Api.Negocio;
using ProjetoRPD.Shared.Model.RegistroRPD;
using System.Security.Claims;

namespace ProjetoRPD.Api.Controller
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class RegistroRpdController : ControllerBase
    {

        private readonly BLRegistroRpd _blRegistroRpd;
        public RegistroRpdController(BLRegistroRpd blRegistroRpd)
        {
            _blRegistroRpd = blRegistroRpd;
        }

        [HttpPost("novo-registro")]
        [Authorize(Roles = "Paciente")]
        public async Task<IActionResult> CriarRegistro([FromBody] CriarRegistroRpdModel model)
        {
            try
            {
                var idClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (string.IsNullOrEmpty(idClaim) || !int.TryParse(idClaim, out int idUsuario)) return Unauthorized(new { erro = "Não foi possível identificar o paciente logado." });
                var registroCriado = await _blRegistroRpd.CriarRegistro(model, idUsuario);

                return Ok(new
                {
                    mensagem = "Registro RPD salvo com sucesso!",
                    registro = registroCriado
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { erro = "Erro interno no servidor.", detalhe = ex.Message });
            }
        }

        [HttpGet("meus-registros")]
        [Authorize(Roles = "Paciente")]
        public async Task<IActionResult> BuscarMeusRegistrosRpd()
        {
            try
            {
                var idClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (string.IsNullOrEmpty(idClaim) || !int.TryParse(idClaim, out int idUsuario)) return Unauthorized(new { erro = "Não foi possível identificar o paciente logado." });

                var registros = await _blRegistroRpd.BuscarRegistrosProprios(idUsuario);
                return Ok(registros);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { erro = "Erro ao buscar seus registros.", detalhe = ex.Message });
            }
        }

        [HttpGet("paciente/{idPaciente}")]
        [Authorize(Roles = "Psicologo" )]
        public async Task<IActionResult> BuscarRegistrosDePaciente(int idPaciente)
        {
            try
            {
                var registros = await _blRegistroRpd.BuscarRegistrosDePaciente(idPaciente);
                return Ok(registros);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { erro = "Erro ao buscar registros do paciente.", detalhe = ex.Message });
            }
        }
        [HttpPut("{idRegistro}")]
        [Authorize(Roles = "Paciente")]
        public async Task<IActionResult> EditarRegistroRpd(int idRegistro, [FromBody] CriarRegistroRpdModel model)
        {
            try
            {
                var idClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (string.IsNullOrEmpty(idClaim) || !int.TryParse(idClaim, out int idUsuario)) return Unauthorized(new { erro = "Usuário não identificado." });
                await _blRegistroRpd.AtualizarRegistro(idRegistro, model, idUsuario);
                return Ok(new { mensagem = "Registro atualizado com sucesso!" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { erro = "Erro ao atualizar.", detalhe = ex.Message });
            }
        }

        [HttpDelete("{idRegistro}")]
        [Authorize(Roles = "Paciente")]
        public async Task<IActionResult> ExcluirRegistroRpd(int idRegistro)
        {
            try
            {
                var idClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (string.IsNullOrEmpty(idClaim) || !int.TryParse(idClaim, out int idUsuario)) return Unauthorized(new { erro = "Usuário não identificado." });
                await _blRegistroRpd.ExcluirRegistro(idRegistro, idUsuario);
                return Ok(new { mensagem = "Registro excluído com sucesso!" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { erro = "Erro ao excluir.", detalhe = ex.Message });
            }
        }
    }
}
