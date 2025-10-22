using DGFIT.Dominio.Entities;

namespace DGFIT.Dominio.Interfaces
{
    public interface ITreinoRepositorio
    {
        Task<IEnumerable<Treino>> ObterTodosAsync();
        Task<Treino> ObterPorIdAsync(int id);
        Task<IEnumerable<Treino>> ObterPorAlunoAsync(int alunoId);
        Task AdicionarAsync(Treino treino);
        Task AtualizarAsync(Treino treino);
        Task RemoverAsync(int id);
    }
}
