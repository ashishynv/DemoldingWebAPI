using DemoldingWebAPI.Data;
using DemoldingWebAPI.Models;
using DemoldingWebAPI.Repositories.IRepositories;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Dynamic;

namespace DemoldingWebAPI.Repositories.Repositories
{
    public class AppLogsRepository : IAppLogsRepository
    {
        private readonly AppDbContext _context;

        public AppLogsRepository(AppDbContext context)
        {
            _context = context;
        }

        private async Task<IEnumerable<dynamic>> ExecuteQueryDynamicAsync(string commandText, SqlParameter[]? parameters = null)
        {
            var results = new List<dynamic>();

            using var connection = new SqlConnection(_context.Database.GetConnectionString());
            await connection.OpenAsync();

            using var command = connection.CreateCommand();
            command.CommandText = commandText;
            if (parameters != null)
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

        public async Task<IEnumerable<AppLogDto>> GetAllAsync(string? machineCode, DateTime? from, DateTime? to)
        {
            var sql = "SELECT * FROM ApplicationLogs WHERE 1=1";

            if (!string.IsNullOrEmpty(machineCode))
                sql += $" AND LogSystem = '{machineCode}'";
            if (from.HasValue)
                sql += $" AND Created >= '{from.Value:yyyy-MM-dd}'";
            if (to.HasValue)
                sql += $" AND Created <= '{to.Value:yyyy-MM-dd}'";

            sql += " ORDER BY RowID DESC";

            var results = await ExecuteQueryDynamicAsync(sql, null);

            return results.Select(r => new AppLogDto
            {
                RowID = r.RowID,
                Category = r.Category,
                LogMessage = r.LogMessage,
                LogType = r.LogType,
                LogSystem = r.LogSystem,
                Created = r.Created
            }).ToList();
        }

        public async Task<AppLogDto?> GetByIdAsync(int id)
        {
            var sql = $"SELECT * FROM ApplicationLogs WHERE RowID = {id}";
            var results = await ExecuteQueryDynamicAsync(sql, null);
            var r = results.FirstOrDefault();

            if (r == null) return null;

            return new AppLogDto
            {
                RowID = r.RowID,
                Category = r.Category,
                LogMessage = r.LogMessage,
                LogType = r.LogType,
                LogSystem = r.LogSystem,
                Created = r.Created
            };
        }

        public async Task<(bool Success, string Message)> CreateAsync(AppLogDto log)
        {
            try
            {
                using var connection = new SqlConnection(_context.Database.GetConnectionString());
                await connection.OpenAsync();

                using var command = connection.CreateCommand();
                command.CommandText = @"INSERT INTO ApplicationLogs (Category, LogMessage, LogType, LogSystem, Created) 
                                        VALUES (@Category, @LogMessage, @LogType, @LogSystem, GETDATE())";

                command.Parameters.Add(new SqlParameter("@Category", log.Category));
                command.Parameters.Add(new SqlParameter("@LogMessage", log.LogMessage));
                command.Parameters.Add(new SqlParameter("@LogType", log.LogType));
                command.Parameters.Add(new SqlParameter("@LogSystem", log.LogSystem));

                await command.ExecuteNonQueryAsync();
                return (true, "Log created successfully.");
            }
            catch (Exception ex)
            {
                var detail = ex.InnerException?.Message ?? ex.Message;
                return (false, $"Error: {detail}");
            }
        }

        public async Task<int> DeleteAsync(int id)
        {
            using var connection = new SqlConnection(_context.Database.GetConnectionString());
            await connection.OpenAsync();

            using var command = connection.CreateCommand();
            command.CommandText = "DELETE FROM ApplicationLogs WHERE RowID = @ID";
            command.Parameters.Add(new SqlParameter("@ID", id));

            return await command.ExecuteNonQueryAsync();
        }
    }
}