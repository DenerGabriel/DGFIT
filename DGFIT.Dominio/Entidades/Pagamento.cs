using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DGFIT.Dominio.Entidades
{
    public class Pagamento
    {
        public int Id { get; set; }
        public int AlunoId { get; set; }
        public decimal Valor { get; set; }
        public DateTime DataPagamento { get; set; }
        public string Status { get; set; } // Ex: Pendente, Pago, Atrasado
        public string Descricao { get; set; }
    }
}