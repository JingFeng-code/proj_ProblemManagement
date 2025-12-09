using prj_ProblemManagement.Infrastructure;
using Dapper;

namespace prj_ProblemManagement.Repositories
{
    public class TestRepository
    {

        private readonly OracleDbConnectionFactory _factory;

        public TestRepository(OracleDbConnectionFactory factory)
        {
            _factory = factory;
        }

        public async Task<string?> GetSysdateAsync()
        {
            using var conn = _factory.CreateConnection();
            var result = await conn.QueryFirstOrDefaultAsync<string>("SELECT TO_CHAR(SYSDATE, 'YYYY-MM-DD HH24:MI:SS') FROM dual");
            return result;
        }
    }
}
