using Dapper;
using DGFIT.Dominio.Entidades;
using DGFIT.Dominio.Interfaces;
using DGFIT.Infra.Database;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DGFIT.Infra.Repositorios
{
    public class PagamentoRepositorio : IPagamentoRepositorio
    {
        private readonly string _connectionString;

        public PagamentoRepositorio(string connectionString)
        {
            _connectionString = connectionString;
        }

        public async Task<IEnumerable<Pagamento>> ObterTodosAsync()
        {
            using var db = new DbSession(_connectionString);
            var sql = @"SELECT id, aluno_id AS AlunoId, valor, data_pagamento AS DataPagamento, 
                               status, descricao
                        FROM pagamentos";
            return await db.Connection.QueryAsync<Pagamento>(sql);
        }

        public async Task<Pagamento> ObterPorIdAsync(int id)
        {
            using var db = new DbSession(_connectionString);
            var sql = @"SELECT id, aluno_id AS AlunoId, valor, data_pagamento AS DataPagamento, 
                               status, descricao
                        FROM pagamentos WHERE id=@Id";
            return await db.Connection.QueryFirstOrDefaultAsync<Pagamento>(sql, new { Id = id });
        }

        public async Task<IEnumerable<Pagamento>> ObterPorAlunoAsync(int alunoId)
        {
            using var db = new DbSession(_connectionString);
            var sql = @"SELECT id, aluno_id AS AlunoId, valor, data_pagamento AS DataPagamento, 
                               status, descricao
                        FROM pagamentos WHERE aluno_id=@AlunoId";
            return await db.Connection.QueryAsync<Pagamento>(sql, new { AlunoId = alunoId });
        }

        public async Task AdicionarAsync(Pagamento pagamento)
        {
            using var db = new DbSession(_connectionString);
            var sql = @"INSERT INTO pagamentos (aluno_id, valor, data_pagamento, status, descricao)
                        VALUES (@AlunoId, @Valor, @DataPagamento, @Status, @Descricao)";
            await db.Connection.ExecuteAsync(sql, pagamento);
        }

        public async Task AtualizarAsync(Pagamento pagamento)
        {
            using var db = new DbSession(_connectionString);
            var sql = @"UPDATE pagamentos SET aluno_id=@AlunoId, valor=@Valor, 
                        data_pagamento=@DataPagamento, status=@Status, descricao=@Descricao
                        WHERE id=@Id";
            await db.Connection.ExecuteAsync(sql, pagamento);
        }

        public async Task RemoverAsync(int id)
        {
            using var db = new DbSession(_connectionString);
            var sql = "DELETE FROM pagamentos WHERE id=@Id";
            await db.Connection.ExecuteAsync(sql, new { Id = id });
        }
    }
}