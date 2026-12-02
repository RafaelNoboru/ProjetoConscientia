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
                Refeicoes = model.Refeicoes.Select(r => new RefeicaoDiarioModel
                {
                    Horario = r.Horario!.Value,
                    OQueComi = r.OQueComi,
                    FomeInicio = r.FomeInicio!.Value,
                    SaciedadeFim = r.SaciedadeFim!.Value,
                    Emocao = r.Emocao,
                    TipoFome = r.TipoFome,
                    SentimentoApos = r.SentimentoApos
                }).ToList()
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
                Refeicoes = model.Refeicoes.Select(r => new RefeicaoDiarioModel
                {
                    IdDiario = idDiario,
                    Horario = r.Horario!.Value,
                    OQueComi = r.OQueComi,
                    FomeInicio = r.FomeInicio!.Value,
                    SaciedadeFim = r.SaciedadeFim!.Value,
                    Emocao = r.Emocao,
                    TipoFome = r.TipoFome,
                    SentimentoApos = r.SentimentoApos
                }).ToList()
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
    }
}
