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
    public class AlunoRepositorio : IAlunoRepositorio
    {
        private readonly string _connectionString;

        public AlunoRepositorio(string connectionString)
        {
            _connectionString = connectionString;
        }

        public async Task<IEnumerable<Aluno>> ObterTodosAsync()
        {
            using var db = new DbSession(_connectionString);
            var sql = "SELECT id, nome, data_nascimento AS DataNascimento, telefone, email FROM alunos";
            return await db.Connection.QueryAsync<Aluno>(sql);
        }

        public async Task<Aluno> ObterPorIdAsync(int id)
        {
            using var db = new DbSession(_connectionString);
            var sql = "SELECT id, nome, data_nascimento AS DataNascimento, telefone, email FROM alunos WHERE id=@Id";
            return await db.Connection.QueryFirstOrDefaultAsync<Aluno>(sql, new { Id = id });
        }

        public async Task AdicionarAsync(Aluno aluno)
        {
            using var db = new DbSession(_connectionString);
            var sql = @"INSERT INTO alunos (nome, data_nascimento, telefone, email)
                        VALUES (@Nome, @DataNascimento, @Telefone, @Email)";
            await db.Connection.ExecuteAsync(sql, aluno);
        }

        public async Task AtualizarAsync(Aluno aluno)
        {
            using var db = new DbSession(_connectionString);
            var sql = @"UPDATE alunos SET nome=@Nome, data_nascimento=@DataNascimento,
                        telefone=@Telefone, email=@Email WHERE id=@Id";
            await db.Connection.ExecuteAsync(sql, aluno);
        }

        public async Task RemoverAsync(int id)
        {
            using var db = new DbSession(_connectionString);
            var sql = "DELETE FROM alunos WHERE id=@Id";
            await db.Connection.ExecuteAsync(sql, new { Id = id });
        }
    }
}
