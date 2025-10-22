using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DGFIT.Dominio.Entidades
{
    public class Aluno
    {
        public int Id { get; set; }  // Deve bater com a coluna "id" da tabela
        public string Nome { get; set; }
        public DateTime? DataNascimento { get; set; }
        public string Telefone { get; set; }
        public string Email { get; set; }
    }
}
