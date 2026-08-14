using DemoldingWebAPI.Data;
using DemoldingWebAPI.Repositories.IRepositories;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Dynamic;

namespace DemoldingWebAPI.Repositories.Repositories
{
    public class ProductionRepository : IProductionRepository
    {
        private readonly AppDbContext _context;

        public ProductionRepository(AppDbContext context)
        {
            _context = context;
        }

        private async Task<List<dynamic>> ExecuteQueryAsync(string commandText, SqlParameter[] parameters)
        {
            var results = new List<dynamic>();

            using var connection = new SqlConnection(_context.Database.GetConnectionString());
            await connection.OpenAsync();

            using var command = connection.CreateCommand();
            command.CommandText = commandText;
            command.Parameters.AddRange(parameters);

            using var reader = await command.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                var row = new ExpandoObject() as IDictionary<string, object?>;
                for (int i = 0; i < reader.FieldCount; i++)
                {
                    var value = reader.GetValue(i);
                    row[reader.GetName(i)] = value == DBNull.Value ? null : value;
                }
                results.Add(row);
            }

            return results;
        }

        public async Task<IEnumerable<dynamic>> GetItemWiseProductionAsync(
            string machineCode, DateTime from, DateTime to)
        {
            var parameters = new[]
            {
                new SqlParameter("@MachineCode", machineCode),
                new SqlParameter("@From", from),
                new SqlParameter("@To", to)
            };
            return await ExecuteQueryAsync(
                "EXEC Proc_getItemWiseProductionDateRangeWise @MachineCode, @From, @To", parameters);
        }

        public async Task<IEnumerable<dynamic>> GetMoldWiseProductionAsync(
            string machineCode, DateTime from, DateTime to)
        {
            var parameters = new[]
            {
                new SqlParameter("@MachineCode", machineCode),
                new SqlParameter("@From", from),
                new SqlParameter("@To", to)
            };
            return await ExecuteQueryAsync(
                "EXEC Proc_getMoldWiseProductionDateRangeWise @MachineCode, @From, @To", parameters);
        }

        public async Task<IEnumerable<dynamic>> GetPlantRunningDetailsAsync(
            string lineCode, DateTime productionDate)
        {
            var parameters = new[]
            {
                new SqlParameter("@LineCode", lineCode),
                new SqlParameter("@ProductionDate", productionDate)
            };
            return await ExecuteQueryAsync(
                "EXEC Proc_GetPlantRunningDtails @LineCode, @ProductionDate", parameters);
        }

        public async Task<IEnumerable<dynamic>> GetLineStatusAsync()
        {
            return await ExecuteQueryAsync(
                "SELECT * FROM Vw_PU_Line_Status", Array.Empty<SqlParameter>());
        }

        public async Task<IEnumerable<dynamic>> GetRejectionSummaryAsync(
            DateTime fromDate, DateTime toDate, string? machineCode)
        {
            var parameters = new[]
            {
                new SqlParameter("@FromDate", fromDate),
                new SqlParameter("@ToDate", toDate),
                new SqlParameter("@MachineCode", (object?)machineCode ?? DBNull.Value)
            };
            return await ExecuteQueryAsync(
                "EXEC Rpt_getWeeklyRejectionSummary @FromDate, @ToDate, @MachineCode", parameters);
        }
    }
}