using Npgsql;
using System.Data;

namespace DGFIT.Infra.Database
{
    public class DbSession : IDisposable
    {
        public IDbConnection Connection { get; }

        public DbSession(string connectionString)
        {
            Connection = new NpgsqlConnection(connectionString);
            Connection.Open();
        }

        public void Dispose()
        {
            if (Connection.State == ConnectionState.Open)
                Connection.Close();
        }
    }
}
