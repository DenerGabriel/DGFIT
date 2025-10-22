using Dapper;
using DGFIT.Dominio.Entities;
using DGFIT.Dominio.Interfaces;
using DGFIT.Infra.Database;

namespace DGFIT.Infra.Repositorios
{
    public class TreinoRepositorio : ITreinoRepositorio
    {
        private readonly string _connectionString;

        public TreinoRepositorio(string connectionString)
        {
            _connectionString = connectionString;
        }

        public async Task<IEnumerable<Treino>> ObterTodosAsync()
        {
            using var db = new DbSession(_connectionString);
            var sql = @"SELECT id, aluno_id AS AlunoId, descricao, data_criacao AS DataCriacao, data_treino AS DataTreino
                        FROM treinos";
            return await db.Connection.QueryAsync<Treino>(sql);
        }

        public async Task<Treino> ObterPorIdAsync(int id)
        {
            using var db = new DbSession(_connectionString);
            var sql = @"SELECT id, aluno_id AS AlunoId, descricao, data_criacao AS DataCriacao, data_treino AS DataTreino
                        FROM treinos WHERE id=@Id";
            return await db.Connection.QueryFirstOrDefaultAsync<Treino>(sql, new { Id = id });
        }

        public async Task<IEnumerable<Treino>> ObterPorAlunoAsync(int alunoId)
        {
            using var db = new DbSession(_connectionString);
            var sql = @"SELECT id, aluno_id AS AlunoId, descricao, data_criacao AS DataCriacao, data_treino AS DataTreino
                        FROM treinos WHERE aluno_id=@AlunoId";
            return await db.Connection.QueryAsync<Treino>(sql, new { AlunoId = alunoId });
        }

        public async Task AdicionarAsync(Treino treino)
        {
            using var db = new DbSession(_connectionString);
            var sql = @"INSERT INTO treinos (aluno_id, descricao, data_criacao, data_treino)
                        VALUES (@AlunoId, @Descricao, @DataCriacao, @DataTreino)";
            await db.Connection.ExecuteAsync(sql, treino);
        }

        public async Task AtualizarAsync(Treino treino)
        {
            using var db = new DbSession(_connectionString);
            var sql = @"UPDATE treinos SET aluno_id=@AlunoId, descricao=@Descricao, data_treino=@DataTreino
                        WHERE id=@Id";
            await db.Connection.ExecuteAsync(sql, treino);
        }

        public async Task RemoverAsync(int id)
        {
            using var db = new DbSession(_connectionString);
            var sql = "DELETE FROM treinos WHERE id=@Id";
            await db.Connection.ExecuteAsync(sql, new { Id = id });
        }
    }
}
