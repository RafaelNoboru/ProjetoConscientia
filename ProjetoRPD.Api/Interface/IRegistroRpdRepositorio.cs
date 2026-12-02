using ProjetoRPD.Shared.Model;

namespace ProjetoRPD.Api.Interface
{
    public interface IRegistroRpdRepositorio
    {
        Task<int> CriarRegistroRpd(RegistroRpdModel registro);
        Task<IEnumerable<RegistroRpdModel>> BuscarRegistrosRpdPorUsuario(int idUsuario);
        Task EditarRegistroRpd(RegistroRpdModel registro);
        Task ExcluirRegistroRpd(int idRegistro, int idUsuario);
    }
}
