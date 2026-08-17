using DemoldingWebAPI.Data;
using DemoldingWebAPI.Repositories.IRepositories;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Dynamic;

namespace DemoldingWebAPI.Repositories.Repositories
{
    public class TraceabilityRepository : ITraceabilityRepository
    {
        private readonly AppDbContext _context;

        public TraceabilityRepository(AppDbContext context)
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

        public async Task<dynamic?> GetByQRCodeNoAsync(string qrCodeNo)
        {
            var sql = $@"SELECT SrNo, BatchCode, CustomerPartNo, Company, ItemName, ERPCode, SerialNo,
                        CreatedDate, CreatedTime, Created, CreatedBy, ManualPrintReason, StringRowId, 
                        MachineCode, ShiftCode, UniqueNumber, MoldNumber, VendorCode, SMCPartNo 
                        FROM tbl_ManualPrintCodes WHERE QRCodeNo = '{qrCodeNo}'";

            var results = await ExecuteQueryDynamicAsync(sql, null);
            return results.FirstOrDefault();
        }

        public async Task<dynamic?> GetBySerialNoAsync(string serialNo)
        {
            var sql = $@"SELECT SrNo, BatchCode, CustomerPartNo, Company, ItemName, ERPCode, SerialNo,
                        CreatedDate, CreatedTime, Created, CreatedBy, ManualPrintReason, StringRowId, 
                        MachineCode, ShiftCode, UniqueNumber, MoldNumber, VendorCode, SMCPartNo 
                        FROM tbl_ManualPrintCodes WHERE SerialNo = '{serialNo}'";

            var results = await ExecuteQueryDynamicAsync(sql, null);
            return results.FirstOrDefault();
        }

        public async Task<IEnumerable<dynamic>> GetByBatchCodeAsync(string batchCode)
        {
            var sql = $@"SELECT SrNo, BatchCode, CustomerPartNo, Company, ItemName, ERPCode, SerialNo,
                        CreatedDate, CreatedTime, Created, CreatedBy, ManualPrintReason, StringRowId, 
                        MachineCode, ShiftCode, UniqueNumber, MoldNumber, VendorCode, SMCPartNo 
                        FROM tbl_ManualPrintCodes WHERE BatchCode = '{batchCode}' ORDER BY SrNo";

            return await ExecuteQueryDynamicAsync(sql, null);
        }

        public async Task<IEnumerable<dynamic>> GetParametersAsync(string stringRowId)
        {
            var parameters = new[]
            {
                new SqlParameter("@StringRowID", stringRowId)
            };

            return await ExecuteQueryDynamicAsync("EXEC Proc_GetTraceability @StringRowID", parameters);
        }
    }
}