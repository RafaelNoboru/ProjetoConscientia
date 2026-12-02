using ProjetoRPD.Api.Interface;
using ProjetoRPD.Shared.Model;
using ProjetoRPD.Shared.Model.RegistroRPD;

namespace ProjetoRPD.Api.Negocio
{
    public class BLRegistroRpd
    {
        private IRegistroRpdRepositorio _registroRpdRepositorio;
        public BLRegistroRpd(IRegistroRpdRepositorio registroRpdRepositorio)
        {
            _registroRpdRepositorio = registroRpdRepositorio;
        }
        public async Task<RegistroRpdModel> CriarRegistro(CriarRegistroRpdModel model, int idUsuario)
        {
            var registroCompleto = new RegistroRpdModel
            {
                IdUsuario = idUsuario,
                DataRegistro = DateTime.Now,
                Situacao = model.Situacao,
                Emocao = model.Emocao,
                IntensidadeEmocao = model.IntensidadeEmocao,
                PensamentoAutomatico = model.PensamentoAutomatico,
                Comportamento = model.Comportamento,
                EvidenciasApoiam = model.EvidenciasApoiam,
                EvidenciasContradizem = model.EvidenciasContradizem,
                PensamentoAlternativo = model.PensamentoAlternativo,
                IntensidadeReavaliacao = model.IntensidadeReavaliacao,
                PrecisaAjudaConsulta = model.PrecisaAjudaConsulta
            };

            int novoId = await _registroRpdRepositorio.CriarRegistroRpd(registroCompleto);
            registroCompleto.IdRegistro = novoId;

            return registroCompleto;
        }
        public async Task<IEnumerable<RegistroRpdModel>> BuscarRegistrosProprios(int idUsuario)
        {
            var registros = await _registroRpdRepositorio.BuscarRegistrosRpdPorUsuario(idUsuario);
            return registros ?? new List<RegistroRpdModel>();
        }
        public async Task<IEnumerable<RegistroRpdModel>> BuscarRegistrosDePaciente(int idPaciente)
        {
            var registros = await _registroRpdRepositorio.BuscarRegistrosRpdPorUsuario(idPaciente);
            return registros ?? new List<RegistroRpdModel>();
        }
        public async Task AtualizarRegistro(int idRegistro, CriarRegistroRpdModel model, int idUsuario)
        {
            var registroAtualizado = new RegistroRpdModel
            {
                IdRegistro = idRegistro,
                IdUsuario = idUsuario,
                Situacao = model.Situacao,
                Emocao = model.Emocao,
                IntensidadeEmocao = model.IntensidadeEmocao,
                PensamentoAutomatico = model.PensamentoAutomatico,
                Comportamento = model.Comportamento,
                EvidenciasApoiam = model.EvidenciasApoiam,
                EvidenciasContradizem = model.EvidenciasContradizem,
                PensamentoAlternativo = model.PensamentoAlternativo,
                IntensidadeReavaliacao = model.IntensidadeReavaliacao,
                PrecisaAjudaConsulta = model.PrecisaAjudaConsulta
            };
            await _registroRpdRepositorio.EditarRegistroRpd(registroAtualizado);
        }
        public async Task ExcluirRegistro(int idRegistro, int idUsuario)
        {
            await _registroRpdRepositorio.ExcluirRegistroRpd(idRegistro, idUsuario);
        }
    }
}
