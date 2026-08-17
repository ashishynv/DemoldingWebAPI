using DemoldingWebAPI.Data;
using DemoldingWebAPI.Models;
using DemoldingWebAPI.Repositories.IRepositories;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Dynamic;

namespace DemoldingWebAPI.Repositories.Repositories
{
    public class ItemRejectionRepository : IItemRejectionRepository
    {
        private readonly AppDbContext _context;

        public ItemRejectionRepository(AppDbContext context)
        {
            _context = context;
        }

        private async Task<IEnumerable<T>> ExecuteQueryAsync<T>(string commandText, SqlParameter[] parameters, Func<SqlDataReader, T> mapFunc)
        {
            var results = new List<T>();

            using var connection = new SqlConnection(_context.Database.GetConnectionString());
            await connection.OpenAsync();

            using var command = connection.CreateCommand();
            command.CommandText = commandText;
            if (parameters != null)
                command.Parameters.AddRange(parameters);

            using var reader = await command.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                results.Add(mapFunc(reader));
            }

            return results;
        }

        private async Task<IEnumerable<dynamic>> ExecuteQueryDynamicAsync(string commandText, SqlParameter[] parameters)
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

        public async Task<IEnumerable<ItemRejectionDto>> GetAllAsync(DateTime? from, DateTime? to)
        {
            var sql = @"SELECT SerialNo, CustomerPartNo, ItemName, ERPCode, MachineCode, ShiftCode, 
                        MoldNumber, VendorCode, SMCPartNo, QCStatus, ReasonCode, Description, QCDate, Created
                        FROM vwgetManualPrintQRCodes 
                        WHERE QCStatus = 'Rejected'";

            if (from.HasValue)
                sql += $" AND Convert(Date, QCDate) >= '{from.Value:yyyy-MM-dd}'";
            if (to.HasValue)
                sql += $" AND Convert(Date, QCDate) <= '{to.Value:yyyy-MM-dd}'";

            sql += " ORDER BY SrNo DESC";

            var results = await ExecuteQueryDynamicAsync(sql, null);

            return results.Select(r => new ItemRejectionDto
            {
                SerialNo = r.SerialNo,
                CustomerPartNo = r.CustomerPartNo,
                ItemName = r.ItemName,
                ERPCode = r.ERPCode,
                MachineCode = r.MachineCode,
                ShiftCode = r.ShiftCode,
                MoldNumber = r.MoldNumber,
                VendorCode = r.VendorCode,
                SMCPartNo = r.SMCPartNo,
                QCStatus = r.QCStatus,
                ReasonCode = r.ReasonCode,
                Description = r.Description,
                QCDate = r.QCDate,
                Created = r.Created
            }).ToList();
        }

        public async Task<ItemRejectionDto?> GetBySerialNoAsync(string serialNo)
        {
            var sql = $@"SELECT SerialNo, CustomerPartNo, ItemName, ERPCode, MachineCode, ShiftCode, 
                        MoldNumber, VendorCode, SMCPartNo, QCStatus, ReasonCode, Description, QCDate, Created
                        FROM vwgetManualPrintQRCodes 
                        WHERE SerialNo = '{serialNo}'";

            var results = await ExecuteQueryDynamicAsync(sql, null);
            var r = results.FirstOrDefault();

            if (r == null)
                return null;

            return new ItemRejectionDto
            {
                SerialNo = r.SerialNo,
                CustomerPartNo = r.CustomerPartNo,
                ItemName = r.ItemName,
                ERPCode = r.ERPCode,
                MachineCode = r.MachineCode,
                ShiftCode = r.ShiftCode,
                MoldNumber = r.MoldNumber,
                VendorCode = r.VendorCode,
                SMCPartNo = r.SMCPartNo,
                QCStatus = r.QCStatus,
                ReasonCode = r.ReasonCode,
                Description = r.Description,
                QCDate = r.QCDate,
                Created = r.Created
            };
        }

        public async Task<IEnumerable<ItemRejectionDto>> GetByMachineAsync(string machineCode, DateTime? from, DateTime? to)
        {
            var sql = $@"SELECT SerialNo, CustomerPartNo, ItemName, ERPCode, MachineCode, ShiftCode, 
                        MoldNumber, VendorCode, SMCPartNo, QCStatus, ReasonCode, Description, QCDate, Created
                        FROM vwgetManualPrintQRCodes 
                        WHERE QCStatus = 'Rejected' AND MachineCode = '{machineCode}'";

            if (from.HasValue)
                sql += $" AND Convert(Date, QCDate) >= '{from.Value:yyyy-MM-dd}'";
            if (to.HasValue)
                sql += $" AND Convert(Date, QCDate) <= '{to.Value:yyyy-MM-dd}'";

            sql += " ORDER BY SrNo DESC";

            var results = await ExecuteQueryDynamicAsync(sql, null);

            return results.Select(r => new ItemRejectionDto
            {
                SerialNo = r.SerialNo,
                CustomerPartNo = r.CustomerPartNo,
                ItemName = r.ItemName,
                ERPCode = r.ERPCode,
                MachineCode = r.MachineCode,
                ShiftCode = r.ShiftCode,
                MoldNumber = r.MoldNumber,
                VendorCode = r.VendorCode,
                SMCPartNo = r.SMCPartNo,
                QCStatus = r.QCStatus,
                ReasonCode = r.ReasonCode,
                Description = r.Description,
                QCDate = r.QCDate,
                Created = r.Created
            }).ToList();
        }

        public async Task<IEnumerable<ReasonCodeDto>> GetReasonCodesAsync()
        {
            return await _context.ReasonCodes
                .Where(r => r.IsActive)
                .Select(r => new ReasonCodeDto
                {
                    ReasonCode = r.Code,
                    Description = r.Description,
                    IsActive = r.IsActive,
                    Rejection_marking_Requirement = r.Rejection_marking_Requirement,
                    Max_Touch = r.Max_Touch,
                    ERPReasonCode = r.ERPReasonCode
                })
                .ToListAsync();
        }

        public async Task<(bool Success, string Message)> RejectItemAsync(ItemQCRequest request, string createdBy)
        {
            try
            {
                using var connection = new SqlConnection(_context.Database.GetConnectionString());
                await connection.OpenAsync();

                using var command = connection.CreateCommand();
                command.CommandText = "Proc_LogItemQCStatus";
                command.CommandType = System.Data.CommandType.StoredProcedure;

                command.Parameters.Add(new SqlParameter("@SerialNo", request.SerialNo));
                command.Parameters.Add(new SqlParameter("@QCStatus", "Rejected"));
                command.Parameters.Add(new SqlParameter("@CreatedBy", createdBy));
                command.Parameters.Add(new SqlParameter("@Remarks", (object?)request.Remarks ?? DBNull.Value));

                var errorParam = new SqlParameter("@ErrorMessage", System.Data.SqlDbType.NVarChar, 500)
                {
                    Direction = System.Data.ParameterDirection.Output
                };
                command.Parameters.Add(errorParam);

                await command.ExecuteNonQueryAsync();

                var message = errorParam.Value?.ToString() ?? "Item rejected successfully.";
                return (true, message);
            }
            catch (Exception ex)
            {
                var detail = ex.InnerException?.Message ?? ex.Message;
                return (false, $"Error: {detail}");
            }
        }

        public async Task<(bool Success, string Message)> AcceptItemAsync(ItemQCRequest request, string createdBy)
        {
            try
            {
                using var connection = new SqlConnection(_context.Database.GetConnectionString());
                await connection.OpenAsync();

                using var command = connection.CreateCommand();
                command.CommandText = "Proc_LogItemQCStatus";
                command.CommandType = System.Data.CommandType.StoredProcedure;

                command.Parameters.Add(new SqlParameter("@SerialNo", request.SerialNo));
                command.Parameters.Add(new SqlParameter("@QCStatus", "Approved"));
                command.Parameters.Add(new SqlParameter("@CreatedBy", createdBy));
                command.Parameters.Add(new SqlParameter("@Remarks", (object?)request.Remarks ?? DBNull.Value));

                var errorParam = new SqlParameter("@ErrorMessage", System.Data.SqlDbType.NVarChar, 500)
                {
                    Direction = System.Data.ParameterDirection.Output
                };
                command.Parameters.Add(errorParam);

                await command.ExecuteNonQueryAsync();

                var message = errorParam.Value?.ToString() ?? "Item accepted successfully.";
                return (true, message);
            }
            catch (Exception ex)
            {
                var detail = ex.InnerException?.Message ?? ex.Message;
                return (false, $"Error: {detail}");
            }
        }

        public async Task<(bool Success, string Message)> UpdateQCStatusAsync(ItemQCRequest request, string createdBy)
        {
            try
            {
                using var connection = new SqlConnection(_context.Database.GetConnectionString());
                await connection.OpenAsync();

                using var command = connection.CreateCommand();
                command.CommandText = "Proc_LogItemQCStatus";
                command.CommandType = System.Data.CommandType.StoredProcedure;

                command.Parameters.Add(new SqlParameter("@SerialNo", request.SerialNo));
                command.Parameters.Add(new SqlParameter("@QCStatus", request.QCStatus));
                command.Parameters.Add(new SqlParameter("@CreatedBy", createdBy));
                command.Parameters.Add(new SqlParameter("@Remarks", (object?)request.Remarks ?? DBNull.Value));

                var errorParam = new SqlParameter("@ErrorMessage", System.Data.SqlDbType.NVarChar, 500)
                {
                    Direction = System.Data.ParameterDirection.Output
                };
                command.Parameters.Add(errorParam);

                await command.ExecuteNonQueryAsync();

                var message = errorParam.Value?.ToString() ?? $"QC Status updated to '{request.QCStatus}' successfully.";
                return (true, message);
            }
            catch (Exception ex)
            {
                var detail = ex.InnerException?.Message ?? ex.Message;
                return (false, $"Error: {detail}");
            }
        }
    }
}