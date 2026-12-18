using ProjetoRPD.Api.Interface;
using ProjetoRPD.Shared.Model.DiarioAlimentar;
using System.Transactions;

namespace ProjetoRPD.Api.Negocio
{
    public class BLDiarioAlimentar
    {
        private readonly IDiarioAlimentarRepositorio _diarioAlimentarRepositorio;
        public BLDiarioAlimentar(IDiarioAlimentarRepositorio diarioAlimentarRepositorio)
        {
            _diarioAlimentarRepositorio = diarioAlimentarRepositorio;
        }

        public async Task<DiarioAlimentarModel> CriarDiario(CriarDiarioAlimentarModel model, int idUsuario)
        {
            if (await _diarioAlimentarRepositorio.ExisteDiarioNaData(idUsuario, model.DataDiario))
                throw new ArgumentException("Já existe um diário alimentar para esta data. Edite o diário existente.");

            var diario = new DiarioAlimentarModel
            {
                IdUsuario = idUsuario,
                DataDiario = model.DataDiario.Date,
                DataCriacao = DateTime.Now,
                Refeicoes = model.Refeicoes.Select(r => MapearRefeicao(r)).ToList()
            };

            using (var transacao = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
            {
                diario.IdDiario = await _diarioAlimentarRepositorio.CriarDiario(diario);

                foreach (var refeicao in diario.Refeicoes)
                    refeicao.IdDiario = diario.IdDiario;

                await _diarioAlimentarRepositorio.CriarRefeicoes(diario.Refeicoes);
                transacao.Complete();
            }

            return diario;
        }

        public async Task<IEnumerable<DiarioAlimentarModel>> BuscarDiariosProprios(int idUsuario)
        {
            return await BuscarDiariosComRefeicoes(idUsuario);
        }

        public async Task<IEnumerable<DiarioAlimentarModel>> BuscarDiariosDePaciente(int idPaciente)
        {
            return await BuscarDiariosComRefeicoes(idPaciente);
        }

        private async Task<IEnumerable<DiarioAlimentarModel>> BuscarDiariosComRefeicoes(int idUsuario)
        {
            var diarios = (await _diarioAlimentarRepositorio.BuscarDiariosPorUsuario(idUsuario))?.ToList() ?? new List<DiarioAlimentarModel>();
            if (!diarios.Any()) return diarios;

            var refeicoes = (await _diarioAlimentarRepositorio.BuscarRefeicoesPorUsuario(idUsuario)).ToLookup(r => r.IdDiario);

            foreach (var diario in diarios)
                diario.Refeicoes = refeicoes[diario.IdDiario].ToList();

            return diarios;
        }

        public async Task AtualizarDiario(int idDiario, CriarDiarioAlimentarModel model, int idUsuario)
        {
            if (await _diarioAlimentarRepositorio.ExisteDiarioNaData(idUsuario, model.DataDiario, idDiario))
                throw new ArgumentException("Já existe outro diário alimentar para esta data.");

            var diarioExistente = await _diarioAlimentarRepositorio.BuscarDiarioPorId(idDiario, idUsuario);
            if (diarioExistente == null)
                throw new KeyNotFoundException("Diário alimentar não encontrado.");

            var diario = new DiarioAlimentarModel
            {
                IdDiario = idDiario,
                IdUsuario = idUsuario,
                DataDiario = model.DataDiario.Date,
                Refeicoes = model.Refeicoes.Select(r => MapearRefeicao(r, idDiario)).ToList()
            };

            using (var transacao = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
            {
                await _diarioAlimentarRepositorio.EditarDiario(diario);
                await _diarioAlimentarRepositorio.ExcluirRefeicoesDoDiario(idDiario);
                await _diarioAlimentarRepositorio.CriarRefeicoes(diario.Refeicoes);
                transacao.Complete();
            }
        }

        public async Task ExcluirDiario(int idDiario, int idUsuario)
        {
            await _diarioAlimentarRepositorio.ExcluirDiario(idDiario, idUsuario);
        }

        private static RefeicaoDiarioModel MapearRefeicao(CriarRefeicaoDiarioModel refeicao, int idDiario = 0) => new()
        {
            IdDiario = idDiario,
            Horario = refeicao.Horario!.Value,
            OQueComi = refeicao.OQueComi,
            FomeInicio = refeicao.FomeInicio!.Value,
            SaciedadeFim = refeicao.SaciedadeFim!.Value,
            Emocoes = refeicao.Emocoes.Distinct().OrderBy(e => e).ToList(),
            TiposFome = refeicao.TiposFome.Distinct().OrderBy(t => t).ToList(),
            SentimentoApos = refeicao.SentimentoApos
        };
    }
}
