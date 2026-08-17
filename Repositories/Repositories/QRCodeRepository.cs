using DemoldingWebAPI.Data;
using DemoldingWebAPI.Models;
using DemoldingWebAPI.Repositories.IRepositories;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Dynamic;

namespace DemoldingWebAPI.Repositories.Repositories
{
    public class QRCodeRepository : IQRCodeRepository
    {
        private readonly AppDbContext _context;

        public QRCodeRepository(AppDbContext context)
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

        public async Task<IEnumerable<QRPrintDto>> GetHistoryAsync(DateTime? from, DateTime? to)
        {
            var sql = "SELECT * FROM vwgetManualPrintQRCodes WHERE 1=1";

            if (from.HasValue)
                sql += $" AND Convert(Date, Created) >= '{from.Value:yyyy-MM-dd}'";
            if (to.HasValue)
                sql += $" AND Convert(Date, Created) <= '{to.Value:yyyy-MM-dd}'";

            sql += " ORDER BY SrNo DESC";

            var results = await ExecuteQueryDynamicAsync(sql, null);

            return results.Select(r => new QRPrintDto
            {
                SrNo = r.SrNo,
                CustomerPartNo = r.CustomerPartNo,
                ItemName = r.ItemName,
                ERPCode = r.ERPCode,
                QRCodeNo = r.QRCodeNo,
                SerialNo = r.SerialNo,
                MachineCode = r.MachineCode,
                ShiftCode = r.ShiftCode,
                MoldNumber = r.MoldNumber,
                CreatedDate = r.CreatedDate,
                CreatedTime = r.CreatedTime,
                CreatedBy = r.CreatedBy,
                ManualPrintReason = r.ManualPrintReason,
                QCStatus = r.QCStatus,
                QCDate = r.QCDate
            }).ToList();
        }

        public async Task<QRPrintDto?> GetHistoryByIdAsync(int srNo)
        {
            var sql = $"SELECT * FROM vwgetManualPrintQRCodes WHERE SrNo = {srNo}";
            var results = await ExecuteQueryDynamicAsync(sql, null);
            var r = results.FirstOrDefault();

            if (r == null) return null;

            return new QRPrintDto
            {
                SrNo = r.SrNo,
                CustomerPartNo = r.CustomerPartNo,
                ItemName = r.ItemName,
                ERPCode = r.ERPCode,
                QRCodeNo = r.QRCodeNo,
                SerialNo = r.SerialNo,
                MachineCode = r.MachineCode,
                ShiftCode = r.ShiftCode,
                MoldNumber = r.MoldNumber,
                CreatedDate = r.CreatedDate,
                CreatedTime = r.CreatedTime,
                CreatedBy = r.CreatedBy,
                ManualPrintReason = r.ManualPrintReason,
                QCStatus = r.QCStatus,
                QCDate = r.QCDate
            };
        }

        public async Task<QRPrintDto?> GetBySerialNoAsync(string serialNo)
        {
            var sql = $"SELECT * FROM vwgetManualPrintQRCodes WHERE SerialNo = '{serialNo}'";
            var results = await ExecuteQueryDynamicAsync(sql, null);
            var r = results.FirstOrDefault();

            if (r == null) return null;

            return new QRPrintDto
            {
                SrNo = r.SrNo,
                CustomerPartNo = r.CustomerPartNo,
                ItemName = r.ItemName,
                ERPCode = r.ERPCode,
                QRCodeNo = r.QRCodeNo,
                SerialNo = r.SerialNo,
                MachineCode = r.MachineCode,
                ShiftCode = r.ShiftCode,
                MoldNumber = r.MoldNumber,
                CreatedDate = r.CreatedDate,
                CreatedTime = r.CreatedTime,
                CreatedBy = r.CreatedBy,
                ManualPrintReason = r.ManualPrintReason,
                QCStatus = r.QCStatus,
                QCDate = r.QCDate
            };
        }

        public async Task<QRPrintDto?> GetByQRCodeNoAsync(string qrCodeNo)
        {
            var sql = $"SELECT * FROM vwgetManualPrintQRCodes WHERE QRCodeNo = '{qrCodeNo}'";
            var results = await ExecuteQueryDynamicAsync(sql, null);
            var r = results.FirstOrDefault();

            if (r == null) return null;

            return new QRPrintDto
            {
                SrNo = r.SrNo,
                CustomerPartNo = r.CustomerPartNo,
                ItemName = r.ItemName,
                ERPCode = r.ERPCode,
                QRCodeNo = r.QRCodeNo,
                SerialNo = r.SerialNo,
                MachineCode = r.MachineCode,
                ShiftCode = r.ShiftCode,
                MoldNumber = r.MoldNumber,
                CreatedDate = r.CreatedDate,
                CreatedTime = r.CreatedTime,
                CreatedBy = r.CreatedBy,
                ManualPrintReason = r.ManualPrintReason,
                QCStatus = r.QCStatus,
                QCDate = r.QCDate
            };
        }

        public async Task<IEnumerable<QRPrintDto>> GetByBatchCodeAsync(string batchCode)
        {
            var sql = $"SELECT * FROM vwgetManualPrintQRCodes WHERE BatchCode = '{batchCode}' ORDER BY SrNo";
            var results = await ExecuteQueryDynamicAsync(sql, null);

            return results.Select(r => new QRPrintDto
            {
                SrNo = r.SrNo,
                CustomerPartNo = r.CustomerPartNo,
                ItemName = r.ItemName,
                ERPCode = r.ERPCode,
                QRCodeNo = r.QRCodeNo,
                SerialNo = r.SerialNo,
                MachineCode = r.MachineCode,
                ShiftCode = r.ShiftCode,
                MoldNumber = r.MoldNumber,
                CreatedDate = r.CreatedDate,
                CreatedTime = r.CreatedTime,
                CreatedBy = r.CreatedBy,
                ManualPrintReason = r.ManualPrintReason,
                QCStatus = r.QCStatus,
                QCDate = r.QCDate
            }).ToList();
        }

        public async Task<PrintCounterDto?> GetCounterAsync(string macAddress)
        {
            var sql = $"SELECT TOP 1 * FROM PrintCounter WHERE MAC_Address = '{macAddress}' ORDER BY PrintDate DESC";
            var results = await ExecuteQueryDynamicAsync(sql, null);
            var r = results.FirstOrDefault();

            if (r == null) return null;

            return new PrintCounterDto
            {
                RowID = r.RowID,
                MAC_Address = r.MAC_Address,
                PrintDate = r.PrintDate,
                StickerInRoll = r.StickerInRoll,
                PrintedStickers = r.PrintedStickers,
                Created = r.Created,
                CreatedBy = r.CreatedBy
            };
        }

        public async Task<(bool Success, string Message)> UpdateCounterAsync(PrintCounterDto counter, string createdBy)
        {
            try
            {
                using var connection = new SqlConnection(_context.Database.GetConnectionString());
                await connection.OpenAsync();

                using var command = connection.CreateCommand();
                command.CommandText = "Proc_UpdatePrintCounter";
                command.CommandType = System.Data.CommandType.StoredProcedure;

                command.Parameters.Add(new SqlParameter("@PrintDate", counter.PrintDate));
                command.Parameters.Add(new SqlParameter("@StickerInRoll", counter.StickerInRoll));
                command.Parameters.Add(new SqlParameter("@PrintedStickers", counter.PrintedStickers));
                command.Parameters.Add(new SqlParameter("@MAC_Address", counter.MAC_Address));
                command.Parameters.Add(new SqlParameter("@CreatedBy", createdBy));

                var errorParam = new SqlParameter("@ErrorMessage", System.Data.SqlDbType.NVarChar, 500)
                {
                    Direction = System.Data.ParameterDirection.Output
                };
                command.Parameters.Add(errorParam);

                await command.ExecuteNonQueryAsync();

                var message = errorParam.Value?.ToString() ?? "Counter updated successfully.";
                return (true, message);
            }
            catch (Exception ex)
            {
                var detail = ex.InnerException?.Message ?? ex.Message;
                return (false, $"Error: {detail}");
            }
        }

        public async Task<string> GetSequenceAsync(string customerPartNo, int method)
        {
            var prcName = method == 1 ? "Proc_getBarCodeSequenceNo" : "Proc_getBarCodeSequenceNo_Method02";

            using var connection = new SqlConnection(_context.Database.GetConnectionString());
            await connection.OpenAsync();

            using var command = connection.CreateCommand();
            command.CommandText = prcName;
            command.CommandType = System.Data.CommandType.StoredProcedure;

            if (method == 1)
                command.Parameters.Add(new SqlParameter("@customerPartNo", customerPartNo));

            var result = await command.ExecuteScalarAsync();
            var seq = result?.ToString() ?? "0000";

            while (seq.Length < 4)
                seq = "0" + seq;

            return seq;
        }

        public async Task<string> GetCurrentShiftAsync(string machineCode)
        {
            using var connection = new SqlConnection(_context.Database.GetConnectionString());
            await connection.OpenAsync();

            using var command = connection.CreateCommand();
            command.CommandText = "proc_getCurrentShiftDetailsRefNew";
            command.CommandType = System.Data.CommandType.StoredProcedure;

            var result = await command.ExecuteScalarAsync();
            return result?.ToString() ?? string.Empty;
        }

        public async Task<QRPrintDto?> GenerateQRCodeAsync(ManualPrintRequest request)
        {
            try
            {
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
                command.Parameters.Add(new SqlParameter("@ManualPrintReason", request.ManualPrintReason));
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
                command.Parameters.Add(new SqlParameter("@ProductionDateTime", request.ProductionDateTime ?? DateTime.Now));

                using var reader = await command.ExecuteReaderAsync();
                if (await reader.ReadAsync())
                {
                    return new QRPrintDto
                    {
                        SrNo = reader.GetInt32(reader.GetOrdinal("SrNo")),
                        CustomerPartNo = reader.GetString(reader.GetOrdinal("CustomerPartNo")),
                        ItemName = reader.GetString(reader.GetOrdinal("ItemName")),
                        ERPCode = reader.GetString(reader.GetOrdinal("ERPCode")),
                        QRCodeNo = reader.GetString(reader.GetOrdinal("QRCodeNo")),
                        SerialNo = reader.GetString(reader.GetOrdinal("SerialNo")),
                        MachineCode = reader.GetString(reader.GetOrdinal("MachineCode")),
                        ShiftCode = reader.GetString(reader.GetOrdinal("ShiftCode")),
                        MoldNumber = reader.GetString(reader.GetOrdinal("MoldNumber")),
                        CreatedDate = reader.GetString(reader.GetOrdinal("CreatedDate")),
                        CreatedTime = reader.GetString(reader.GetOrdinal("CreatedTime")),
                        CreatedBy = reader.GetString(reader.GetOrdinal("CreatedBy"))
                    };
                }
                return null;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public async Task<IEnumerable<QRPrintDto>> ManualPrintAsync(ManualPrintRequest request, string reason)
        {
            request.ManualPrintReason = reason;
            var result = await GenerateQRCodeAsync(request);
            return result != null ? new List<QRPrintDto> { result } : new List<QRPrintDto>();
        }
    }
}