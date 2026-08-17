using DemoldingWebAPI.Data;
using DemoldingWebAPI.Models;
using DemoldingWebAPI.Repositories.IRepositories;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Dynamic;

namespace DemoldingWebAPI.Repositories.Repositories
{
    public class PartImageRepository : IPartImageRepository
    {
        private readonly AppDbContext _context;

        public PartImageRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<PartImageDto?> GetByERPCodeAsync(string erpCode)
        {
            using var connection = new SqlConnection(_context.Database.GetConnectionString());
            await connection.OpenAsync();

            using var command = connection.CreateCommand();
            command.CommandText = "SELECT ERPCode, ImageData, MarkedImageData FROM PU_PartImages WHERE ERPCode = @ERPCode";
            command.Parameters.Add(new SqlParameter("@ERPCode", erpCode));

            using var reader = await command.ExecuteReaderAsync();
            if (await reader.ReadAsync())
            {
                return new PartImageDto
                {
                    ERPCode = reader.GetString(0),
                    ImageBase64 = Convert.ToBase64String((byte[])reader[1]),
                    MarkedImageBase64 = reader.IsDBNull(2) ? null : Convert.ToBase64String((byte[])reader[2])
                };
            }
            return null;
        }

        public async Task<(bool Success, string Message)> UploadAsync(PartImageDto image, string createdBy)
        {
            try
            {
                var imageData = Convert.FromBase64String(image.ImageBase64 ?? "");

                using var connection = new SqlConnection(_context.Database.GetConnectionString());
                await connection.OpenAsync();

                using var command = connection.CreateCommand();
                command.CommandText = @"INSERT INTO PU_PartImages (ERPCode, ImageData, Created, CreatedBy, Modified, ModifiedBy) 
                                        VALUES (@ERPCode, @ImageData, GETDATE(), @CreatedBy, GETDATE(), @CreatedBy)";
                command.Parameters.Add(new SqlParameter("@ERPCode", image.ERPCode));
                command.Parameters.Add(new SqlParameter("@ImageData", imageData));
                command.Parameters.Add(new SqlParameter("@CreatedBy", createdBy));

                await command.ExecuteNonQueryAsync();
                return (true, "Image uploaded successfully.");
            }
            catch (Exception ex)
            {
                return (false, $"Error: {ex.Message}");
            }
        }

        public async Task<(bool Success, string Message)> UpdateAsync(PartImageDto image, string modifiedBy)
        {
            try
            {
                var imageData = Convert.FromBase64String(image.ImageBase64 ?? "");

                using var connection = new SqlConnection(_context.Database.GetConnectionString());
                await connection.OpenAsync();

                using var command = connection.CreateCommand();
                command.CommandText = @"UPDATE PU_PartImages SET ImageData = @ImageData, Modified = GETDATE(), ModifiedBy = @ModifiedBy 
                                        WHERE ERPCode = @ERPCode";
                command.Parameters.Add(new SqlParameter("@ERPCode", image.ERPCode));
                command.Parameters.Add(new SqlParameter("@ImageData", imageData));
                command.Parameters.Add(new SqlParameter("@ModifiedBy", modifiedBy));

                var rows = await command.ExecuteNonQueryAsync();
                return rows > 0 ? (true, "Image updated successfully.") : (false, "Image not found.");
            }
            catch (Exception ex)
            {
                return (false, $"Error: {ex.Message}");
            }
        }

        public async Task<int> DeleteAsync(string erpCode)
        {
            using var connection = new SqlConnection(_context.Database.GetConnectionString());
            await connection.OpenAsync();

            using var command = connection.CreateCommand();
            command.CommandText = "DELETE FROM PU_PartImages WHERE ERPCode = @ERPCode";
            command.Parameters.Add(new SqlParameter("@ERPCode", erpCode));

            return await command.ExecuteNonQueryAsync();
        }

        public async Task<(bool Success, string Message)> SaveMarkingAsync(PartMarkSelectionDto selection)
        {
            try
            {
                using var connection = new SqlConnection(_context.Database.GetConnectionString());
                await connection.OpenAsync();

                foreach (var point in selection.Points)
                {
                    using var command = connection.CreateCommand();
                    command.CommandText = @"INSERT INTO PU_Part_MarkSelections (ERPCode, SelectionCode, RowIndex, ColIndex) 
                                            VALUES (@ERPCode, @SelectionCode, @RowIndex, @ColIndex)";
                    command.Parameters.Add(new SqlParameter("@ERPCode", selection.ERPCode));
                    command.Parameters.Add(new SqlParameter("@SelectionCode", selection.SelectionCode));
                    command.Parameters.Add(new SqlParameter("@RowIndex", point.RowIndex));
                    command.Parameters.Add(new SqlParameter("@ColIndex", point.ColIndex));
                    await command.ExecuteNonQueryAsync();
                }
                return (true, "Marking saved successfully.");
            }
            catch (Exception ex)
            {
                return (false, $"Error: {ex.Message}");
            }
        }

        public async Task<IEnumerable<PartMarkSelectionDto>> GetMarkingsAsync(string erpCode)
        {
            var result = new List<PartMarkSelectionDto>();

            using var connection = new SqlConnection(_context.Database.GetConnectionString());
            await connection.OpenAsync();

            using var command = connection.CreateCommand();
            command.CommandText = "SELECT SelectionCode, RowIndex, ColIndex FROM PU_Part_MarkSelections WHERE ERPCode = @ERPCode";
            command.Parameters.Add(new SqlParameter("@ERPCode", erpCode));

            using var reader = await command.ExecuteReaderAsync();
            var dict = new Dictionary<string, List<MarkPoint>>();

            while (await reader.ReadAsync())
            {
                var code = reader.GetString(0);
                var point = new MarkPoint
                {
                    RowIndex = reader.GetInt32(1),
                    ColIndex = reader.GetInt32(2)
                };

                if (!dict.ContainsKey(code))
                    dict[code] = new List<MarkPoint>();
                dict[code].Add(point);
            }

            foreach (var kvp in dict)
            {
                result.Add(new PartMarkSelectionDto
                {
                    ERPCode = erpCode,
                    SelectionCode = kvp.Key,
                    Points = kvp.Value
                });
            }

            return result;
        }

        public async Task<int> DeleteMarkingAsync(string erpCode, string selectionCode)
        {
            using var connection = new SqlConnection(_context.Database.GetConnectionString());
            await connection.OpenAsync();

            using var command = connection.CreateCommand();
            command.CommandText = "DELETE FROM PU_Part_MarkSelections WHERE ERPCode = @ERPCode AND SelectionCode = @SelectionCode";
            command.Parameters.Add(new SqlParameter("@ERPCode", erpCode));
            command.Parameters.Add(new SqlParameter("@SelectionCode", selectionCode));

            return await command.ExecuteNonQueryAsync();
        }
    }
}