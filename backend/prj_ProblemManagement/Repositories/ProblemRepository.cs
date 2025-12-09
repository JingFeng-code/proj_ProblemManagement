using prj_ProblemManagement.Infrastructure;
using prj_ProblemManagement.Models;
using Dapper;

namespace prj_ProblemManagement.Repositories
{
    public class ProblemRepository
    {

        private readonly OracleDbConnectionFactory _factory;

        public ProblemRepository(OracleDbConnectionFactory factory)
        {
            _factory = factory;
        }

        public async Task<IEnumerable<ProblemDto>> GetAllAsync()
        {
            using var conn = _factory.CreateConnection();

            var sql = @"SELECT 
                            PROBLEM_ID AS ProblemId,
                            SOURCE,
                            TITLE,
                            DESCRIPTION,
                            EQUIPMENT_ID AS EquipmentId,
                            SEVERITY,
                            STATUS,
                            CREATED_AT AS CreatedAt,
                            UPDATED_AT AS UpdatedAt,
                            CREATED_BY AS CreatedBy,
                            LOCATION_ID AS LocationId
                        FROM RISH_PROBLEM
                        ORDER BY CREATED_AT DESC";

            return await conn.QueryAsync<ProblemDto>(sql);
        }

        public async Task<ProblemDto?> GetByIdAsync(string id)
        {
            using var conn = _factory.CreateConnection();

            var sql = @"SELECT 
                            PROBLEM_ID AS ProblemId,
                            SOURCE,
                            TITLE,
                            DESCRIPTION,
                            EQUIPMENT_ID AS EquipmentId,
                            SEVERITY,
                            STATUS,
                            CREATED_AT AS CreatedAt,
                            UPDATED_AT AS UpdatedAt,
                            CREATED_BY AS CreatedBy,
                            LOCATION_ID AS LocationId
                        FROM RISH_PROBLEM
                        WHERE PROBLEM_ID = :Id";

            return await conn.QueryFirstOrDefaultAsync<ProblemDto>(sql, new { Id = id });
        }

        public async Task<int> CreateAsync(ProblemDto model)
        {
            using var conn = _factory.CreateConnection();

            var sql = @"INSERT INTO RISH_PROBLEM (
                            PROBLEM_ID, SOURCE, TITLE, DESCRIPTION, EQUIPMENT_ID, SEVERITY, STATUS,
                            CREATED_AT, UPDATED_AT, CREATED_BY, LOCATION_ID
                        )
                        VALUES (
                            :ProblemId, :Source, :Title, :Description, :EquipmentId, :Severity, :Status,
                            SYSDATE, NULL, :CreatedBy, :LocationId
                        )";

            return await conn.ExecuteAsync(sql, model);
        }

        public async Task<int> UpdateAsync(ProblemDto model)
        {
            using var conn = _factory.CreateConnection();

            var sql = @"UPDATE RISH_PROBLEM SET
                            SOURCE = :Source,
                            TITLE = :Title,
                            DESCRIPTION = :Description,
                            EQUIPMENT_ID = :EquipmentId,
                            SEVERITY = :Severity,
                            STATUS = :Status,
                            UPDATED_AT = SYSDATE,
                            CREATED_BY = :CreatedBy,
                            LOCATION_ID = :LocationId
                        WHERE PROBLEM_ID = :ProblemId";

            return await conn.ExecuteAsync(sql, model);
        }

        public async Task<int> DeleteAsync(string id)
        {
            using var conn = _factory.CreateConnection();

            var sql = @"DELETE FROM RISH_PROBLEM WHERE PROBLEM_ID = :Id";

            return await conn.ExecuteAsync(sql, new { Id = id });
        }
    }
}
