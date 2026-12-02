using ProjetoRPD.Shared.Model.DiarioAlimentar;

namespace ProjetoRPD.Api.Interface
{
    public interface IDiarioAlimentarRepositorio
    {
        Task<int> CriarDiario(DiarioAlimentarModel diario);
        Task CriarRefeicoes(IEnumerable<RefeicaoDiarioModel> refeicoes);
        Task<IEnumerable<DiarioAlimentarModel>> BuscarDiariosPorUsuario(int idUsuario);
        Task<DiarioAlimentarModel?> BuscarDiarioPorId(int idDiario, int idUsuario);
        Task<IEnumerable<RefeicaoDiarioModel>> BuscarRefeicoesPorUsuario(int idUsuario);
        Task<bool> ExisteDiarioNaData(int idUsuario, DateTime dataDiario, int? ignorarIdDiario = null);
        Task EditarDiario(DiarioAlimentarModel diario);
        Task ExcluirRefeicoesDoDiario(int idDiario);
        Task ExcluirDiario(int idDiario, int idUsuario);
    }
}
