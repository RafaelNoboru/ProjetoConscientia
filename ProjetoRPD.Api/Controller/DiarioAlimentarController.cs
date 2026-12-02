using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProjetoRPD.Api.Negocio;
using ProjetoRPD.Shared.Model.DiarioAlimentar;
using System.Security.Claims;

namespace ProjetoRPD.Api.Controller
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class DiarioAlimentarController : ControllerBase
    {
        private readonly BLDiarioAlimentar _blDiarioAlimentar;
        public DiarioAlimentarController(BLDiarioAlimentar blDiarioAlimentar)
        {
            _blDiarioAlimentar = blDiarioAlimentar;
        }

        [HttpPost("novo-diario")]
        [Authorize(Roles = "Paciente")]
        public async Task<IActionResult> CriarDiario([FromBody] CriarDiarioAlimentarModel model)
        {
            try
            {
                if (!TentarObterIdUsuario(out int idUsuario)) return Unauthorized(new { erro = "Não foi possível identificar o paciente logado." });

                var diarioCriado = await _blDiarioAlimentar.CriarDiario(model, idUsuario);
                return Ok(new
                {
                    mensagem = "Diário alimentar salvo com sucesso!",
                    diario = diarioCriado
                });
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

        [HttpGet("meus-diarios")]
        [Authorize(Roles = "Paciente")]
        public async Task<IActionResult> BuscarMeusDiarios()
        {
            try
            {
                if (!TentarObterIdUsuario(out int idUsuario)) return Unauthorized(new { erro = "Não foi possível identificar o paciente logado." });

                var diarios = await _blDiarioAlimentar.BuscarDiariosProprios(idUsuario);
                return Ok(diarios);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { erro = "Erro ao buscar seus diários alimentares.", detalhe = ex.Message });
            }
        }

        [HttpGet("paciente/{idPaciente}")]
        [Authorize(Roles = "Psicologo")]
        public async Task<IActionResult> BuscarDiariosDePaciente(int idPaciente)
        {
            try
            {
                var diarios = await _blDiarioAlimentar.BuscarDiariosDePaciente(idPaciente);
                return Ok(diarios);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { erro = "Erro ao buscar diários alimentares do paciente.", detalhe = ex.Message });
            }
        }

        [HttpPut("{idDiario}")]
        [Authorize(Roles = "Paciente")]
        public async Task<IActionResult> EditarDiario(int idDiario, [FromBody] CriarDiarioAlimentarModel model)
        {
            try
            {
                if (!TentarObterIdUsuario(out int idUsuario)) return Unauthorized(new { erro = "Usuário não identificado." });

                await _blDiarioAlimentar.AtualizarDiario(idDiario, model, idUsuario);
                return Ok(new { mensagem = "Diário alimentar atualizado com sucesso!" });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { erro = ex.Message });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { erro = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { erro = "Erro ao atualizar.", detalhe = ex.Message });
            }
        }

        [HttpDelete("{idDiario}")]
        [Authorize(Roles = "Paciente")]
        public async Task<IActionResult> ExcluirDiario(int idDiario)
        {
            try
            {
                if (!TentarObterIdUsuario(out int idUsuario)) return Unauthorized(new { erro = "Usuário não identificado." });

                await _blDiarioAlimentar.ExcluirDiario(idDiario, idUsuario);
                return Ok(new { mensagem = "Diário alimentar excluído com sucesso!" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { erro = "Erro ao excluir.", detalhe = ex.Message });
            }
        }

        private bool TentarObterIdUsuario(out int idUsuario)
        {
            idUsuario = 0;
            var idClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return !string.IsNullOrEmpty(idClaim) && int.TryParse(idClaim, out idUsuario);
        }
    }
}
