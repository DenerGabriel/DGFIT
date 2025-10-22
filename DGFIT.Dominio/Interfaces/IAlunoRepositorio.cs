using DGFIT.Dominio.Entidades;

namespace DGFIT.Dominio.Interfaces
{
    public interface IAlunoRepositorio
    {
        Task<IEnumerable<Aluno>> ObterTodosAsync();
        Task<Aluno> ObterPorIdAsync(int id);
        Task AdicionarAsync(Aluno aluno);
        Task AtualizarAsync(Aluno aluno);
        Task RemoverAsync(int id);
    }
}
