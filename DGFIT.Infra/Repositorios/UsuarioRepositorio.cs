using Dapper;
using DGFIT.Dominio.Entidades;
using DGFIT.Dominio.Interfaces;
using DGFIT.Infra.Database;
using Npgsql;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DGFIT.Infra.Repositorios
{
    public class UsuarioRepositorio : IUsuarioRepositorio
    {
        private readonly string _connectionString;

        public UsuarioRepositorio(string connectionString)
        {
            _connectionString = connectionString;
        }

        public async Task<IEnumerable<Usuario>> ObterTodosAsync()
        {
            using var db = new DbSession(_connectionString);
            var sql = "SELECT id, nome, email, senha_hash AS SenhaHash, data_criacao AS DataCriacao FROM usuarios";
            return await db.Connection.QueryAsync<Usuario>(sql);
        }

        public async Task<Usuario> ObterPorIdAsync(int id)
        {
            using var db = new DbSession(_connectionString);
            var sql = "SELECT id, nome, email, senha_hash AS SenhaHash, data_criacao AS DataCriacao FROM usuarios WHERE id=@Id";
            return await db.Connection.QueryFirstOrDefaultAsync<Usuario>(sql, new { Id = id });
        }

        public async Task<Usuario> ObterPorEmailAsync(string email)
        {
            using var db = new DbSession(_connectionString);
            var sql = "SELECT id, nome, email, senha_hash AS SenhaHash, data_criacao AS DataCriacao FROM usuarios WHERE email=@Email";
            return await db.Connection.QueryFirstOrDefaultAsync<Usuario>(sql, new { Email = email });
        }

        public async Task AdicionarAsync(Usuario usuario)
        {
            using var db = new DbSession(_connectionString);
            var sql = @"INSERT INTO usuarios (nome, email, senha_hash, data_criacao)
                        VALUES (@Nome, @Email, @SenhaHash, @DataCriacao)";
            await db.Connection.ExecuteAsync(sql, usuario);
        }

        public async Task AtualizarAsync(Usuario usuario)
        {
            using var db = new DbSession(_connectionString);
            var sql = @"UPDATE usuarios SET nome=@Nome, email=@Email, senha_hash=@SenhaHash
                        WHERE id=@Id";
            await db.Connection.ExecuteAsync(sql, usuario);
        }

        public async Task RemoverAsync(int id)
        {
            using var db = new DbSession(_connectionString);
            var sql = "DELETE FROM usuarios WHERE id=@Id";
            await db.Connection.ExecuteAsync(sql, new { Id = id });
        }
    }
}
