using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DGFIT.Dominio.Entities
{
    public class Treino
    {
        public int Id { get; set; }
        public int AlunoId { get; set; }
        public string Descricao { get; set; }
        public DateTime DataCriacao { get; set; }
        public DateTime? DataTreino { get; set; }  // Opcional
    }
}
