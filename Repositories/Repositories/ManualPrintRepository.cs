using DemoldingWebAPI.Data;
using DemoldingWebAPI.Models;
using DemoldingWebAPI.Repositories.IRepositories;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Dynamic;

namespace DemoldingWebAPI.Repositories.Repositories
{
    public class ManualPrintRepository : IManualPrintRepository
    {
        private readonly AppDbContext _context;

        public ManualPrintRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<dynamic>> GetByDateAsync(DateTime from, DateTime to)
        {
            var results = new List<dynamic>();

            using var connection = new SqlConnection(_context.Database.GetConnectionString());
            await connection.OpenAsync();

            using var command = connection.CreateCommand();
            command.CommandText = @"SELECT * FROM vwgetManualPrintQRCodes 
                                     WHERE Convert(Date, Created) BETWEEN @From AND @To 
                                     ORDER BY SrNo DESC";
            command.Parameters.Add(new SqlParameter("@From", from.Date));
            command.Parameters.Add(new SqlParameter("@To", to.Date));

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

        public async Task<IEnumerable<dynamic>> SaveAsync(ManualPrintRequest request, string reason)
        {
            var results = new List<dynamic>();

            using var connection = new SqlConnection(_context.Database.GetConnectionString());
            await connection.OpenAsync();

            using var command = connection.CreateCommand();
            command.CommandText = "Proc_InsertManualPrintCodes";
            command.CommandType = System.Data.CommandType.StoredProcedure;

            command.Parameters.Add(new SqlParameter("@BatchCode", request.BatchCode));
            command.Parameters.Add(new SqlParameter("@CustomerPartNo", request.CustomerPartNo));
            command.Parameters.Add(new SqlParameter("@Company", request.Company));
            command.Parameters.Add(new SqlParameter("@ItemName", request.ItemName));
            command.Parameters.Add(new SqlParameter("@ERPCode", request.ERPCode));
            command.Parameters.Add(new SqlParameter("@SerialNo", request.SerialNo));
            command.Parameters.Add(new SqlParameter("@CreatedDate", request.CreatedDate));
            command.Parameters.Add(new SqlParameter("@CreatedTime", request.CreatedTime));
            command.Parameters.Add(new SqlParameter("@CreatedBy", request.CreatedBy));
            command.Parameters.Add(new SqlParameter("@ManualPrintReason", reason));
            command.Parameters.Add(new SqlParameter("@StringRowId", request.StringRowId));
            command.Parameters.Add(new SqlParameter("@MachineCode", request.MachineCode));
            command.Parameters.Add(new SqlParameter("@ShiftCode", request.ShiftCode));
            command.Parameters.Add(new SqlParameter("@UniqueNumber", request.UniqueNumber));
            command.Parameters.Add(new SqlParameter("@MoldNumber", request.MoldNumber));
            command.Parameters.Add(new SqlParameter("@VendorCode", request.VendorCode));
            command.Parameters.Add(new SqlParameter("@SMCPartNo", request.SMCPartNo));
            command.Parameters.Add(new SqlParameter("@Machine_Prn_Type", request.Machine_Prn_Type));
            command.Parameters.Add(new SqlParameter("@ThreadID", request.ThreadID));
            command.Parameters.Add(new SqlParameter("@QRCodeNo", request.QRCodeNo));
            command.Parameters.Add(new SqlParameter("@ItemNickName", request.ItemNickName));
            command.Parameters.Add(new SqlParameter("@ItemCode", request.ItemCode));
            command.Parameters.Add(new SqlParameter("@ProductionDateTime", (object?)request.ProductionDateTime ?? DateTime.Now));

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
    }
}