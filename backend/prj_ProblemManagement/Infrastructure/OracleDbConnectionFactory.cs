using Oracle.ManagedDataAccess.Client;
using System.Data;

namespace prj_ProblemManagement.Infrastructure
{
    public class OracleDbConnectionFactory
    {
        private readonly string _connectionString;

        public OracleDbConnectionFactory(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("OracleDb")!;
        }

        public IDbConnection CreateConnection()
        {
            return new OracleConnection(_connectionString);
        }
    }
}
