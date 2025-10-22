using DGFIT.Dominio.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DGFIT.Dominio.Interfaces
{
    public interface IPagamentoRepositorio
    {
        Task<IEnumerable<Pagamento>> ObterTodosAsync();
        Task<Pagamento> ObterPorIdAsync(int id);
        Task<IEnumerable<Pagamento>> ObterPorAlunoAsync(int alunoId);
        Task AdicionarAsync(Pagamento pagamento);
        Task AtualizarAsync(Pagamento pagamento);
        Task RemoverAsync(int id);
    }
}