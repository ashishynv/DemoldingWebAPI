using DemoldingWebAPI.Data;
using DemoldingWebAPI.Models;
using DemoldingWebAPI.Repositories.IRepositories;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace DemoldingWebAPI.Repositories.Repositories
{
    public class BC365AgentRepository : IBC365AgentRepository
    {
        private readonly AppDbContext _context;

        public BC365AgentRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<BC365AgentDto>> GetAllAsync()
        {
            var agents = new List<BC365AgentDto>();

            using var connection = new SqlConnection(_context.Database.GetConnectionString());
            await connection.OpenAsync();

            using var command = connection.CreateCommand();
            command.CommandText = "SELECT * FROM BC365_Agent_Setup ORDER BY ID";
            command.CommandType = System.Data.CommandType.Text;

            using var reader = await command.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                agents.Add(new BC365AgentDto
                {
                    ID = reader.GetInt32(reader.GetOrdinal("ID")),
                    TimeSchedule = reader.GetString(reader.GetOrdinal("TimeSchedule")),
                    EmailTo = reader.GetString(reader.GetOrdinal("EmailTo")),
                    EmailCC = reader.IsDBNull(reader.GetOrdinal("EmailCC")) ? null : reader.GetString(reader.GetOrdinal("EmailCC")),
                    APIUsername = reader.GetString(reader.GetOrdinal("APIUsername")),
                    APIPassword = reader.GetString(reader.GetOrdinal("APIPassword")),
                    APIURL = reader.GetString(reader.GetOrdinal("APIURL")),
                    IntervalSeconds = reader.GetInt32(reader.GetOrdinal("IntervalSeconds")),
                    SenderEmailID = reader.GetString(reader.GetOrdinal("SenderEmailID")),
                    SenderEmailPassword = reader.GetString(reader.GetOrdinal("SenderEmailPassword")),
                    SMTPClient = reader.GetString(reader.GetOrdinal("SMTPClient")),
                    SMTPPort = reader.GetInt32(reader.GetOrdinal("SMTPPort")),
                    EnableSSL = reader.GetBoolean(reader.GetOrdinal("EnableSSL"))
                });
            }

            return agents;
        }

        public async Task<BC365AgentDto?> GetByIdAsync(int id)
        {
            using var connection = new SqlConnection(_context.Database.GetConnectionString());
            await connection.OpenAsync();

            using var command = connection.CreateCommand();
            command.CommandText = "SELECT * FROM BC365_Agent_Setup WHERE ID = @ID";
            command.Parameters.Add(new SqlParameter("@ID", id));

            using var reader = await command.ExecuteReaderAsync();
            if (await reader.ReadAsync())
            {
                return new BC365AgentDto
                {
                    ID = reader.GetInt32(reader.GetOrdinal("ID")),
                    TimeSchedule = reader.GetString(reader.GetOrdinal("TimeSchedule")),
                    EmailTo = reader.GetString(reader.GetOrdinal("EmailTo")),
                    EmailCC = reader.IsDBNull(reader.GetOrdinal("EmailCC")) ? null : reader.GetString(reader.GetOrdinal("EmailCC")),
                    APIUsername = reader.GetString(reader.GetOrdinal("APIUsername")),
                    APIPassword = reader.GetString(reader.GetOrdinal("APIPassword")),
                    APIURL = reader.GetString(reader.GetOrdinal("APIURL")),
                    IntervalSeconds = reader.GetInt32(reader.GetOrdinal("IntervalSeconds")),
                    SenderEmailID = reader.GetString(reader.GetOrdinal("SenderEmailID")),
                    SenderEmailPassword = reader.GetString(reader.GetOrdinal("SenderEmailPassword")),
                    SMTPClient = reader.GetString(reader.GetOrdinal("SMTPClient")),
                    SMTPPort = reader.GetInt32(reader.GetOrdinal("SMTPPort")),
                    EnableSSL = reader.GetBoolean(reader.GetOrdinal("EnableSSL"))
                };
            }

            return null;
        }

        public async Task<(bool Success, string Message)> CreateAsync(BC365AgentDto agent, string createdBy)
        {
            try
            {
                using var connection = new SqlConnection(_context.Database.GetConnectionString());
                await connection.OpenAsync();

                using var command = connection.CreateCommand();
                command.CommandText = "sp_Insert_BC365_Agent_Setup";
                command.CommandType = System.Data.CommandType.StoredProcedure;

                command.Parameters.Add(new SqlParameter("@TimeSchedule", agent.TimeSchedule));
                command.Parameters.Add(new SqlParameter("@EmailTo", agent.EmailTo));
                command.Parameters.Add(new SqlParameter("@EmailCC", (object?)agent.EmailCC ?? DBNull.Value));
                command.Parameters.Add(new SqlParameter("@APIUsername", agent.APIUsername));
                command.Parameters.Add(new SqlParameter("@APIPassword", agent.APIPassword));
                command.Parameters.Add(new SqlParameter("@APIURL", agent.APIURL));
                command.Parameters.Add(new SqlParameter("@IntervalSeconds", agent.IntervalSeconds));
                command.Parameters.Add(new SqlParameter("@SenderEmailID", agent.SenderEmailID));
                command.Parameters.Add(new SqlParameter("@SenderEmailPassword", agent.SenderEmailPassword));
                command.Parameters.Add(new SqlParameter("@SMTPClient", agent.SMTPClient));
                command.Parameters.Add(new SqlParameter("@SMTPPort", agent.SMTPPort));
                command.Parameters.Add(new SqlParameter("@EnableSSL", agent.EnableSSL));

                var errorParam = new SqlParameter("@ErrorMessage", System.Data.SqlDbType.NVarChar, 500)
                {
                    Direction = System.Data.ParameterDirection.Output
                };
                command.Parameters.Add(errorParam);

                await command.ExecuteNonQueryAsync();

                var message = errorParam.Value?.ToString() ?? "Agent created successfully.";
                return (true, message);
            }
            catch (Exception ex)
            {
                var detail = ex.InnerException?.Message ?? ex.Message;
                return (false, $"Error: {detail}");
            }
        }

        public async Task<(bool Success, string Message)> UpdateAsync(BC365AgentDto agent, string modifiedBy)
        {
            try
            {
                using var connection = new SqlConnection(_context.Database.GetConnectionString());
                await connection.OpenAsync();

                using var command = connection.CreateCommand();
                command.CommandText = "sp_Update_BC365_Agent_Setup";
                command.CommandType = System.Data.CommandType.StoredProcedure;

                command.Parameters.Add(new SqlParameter("@ID", agent.ID));
                command.Parameters.Add(new SqlParameter("@TimeSchedule", agent.TimeSchedule));
                command.Parameters.Add(new SqlParameter("@EmailTo", agent.EmailTo));
                command.Parameters.Add(new SqlParameter("@EmailCC", (object?)agent.EmailCC ?? DBNull.Value));
                command.Parameters.Add(new SqlParameter("@APIUsername", agent.APIUsername));
                command.Parameters.Add(new SqlParameter("@APIPassword", agent.APIPassword));
                command.Parameters.Add(new SqlParameter("@APIURL", agent.APIURL));
                command.Parameters.Add(new SqlParameter("@IntervalSeconds", agent.IntervalSeconds));
                command.Parameters.Add(new SqlParameter("@SenderEmailID", agent.SenderEmailID));
                command.Parameters.Add(new SqlParameter("@SenderEmailPassword", agent.SenderEmailPassword));
                command.Parameters.Add(new SqlParameter("@SMTPClient", agent.SMTPClient));
                command.Parameters.Add(new SqlParameter("@SMTPPort", agent.SMTPPort));
                command.Parameters.Add(new SqlParameter("@EnableSSL", agent.EnableSSL));

                var errorParam = new SqlParameter("@ErrorMessage", System.Data.SqlDbType.NVarChar, 500)
                {
                    Direction = System.Data.ParameterDirection.Output
                };
                command.Parameters.Add(errorParam);

                await command.ExecuteNonQueryAsync();

                var message = errorParam.Value?.ToString() ?? "Agent updated successfully.";
                return (true, message);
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
            command.CommandText = "DELETE FROM BC365_Agent_Setup WHERE ID = @ID";
            command.Parameters.Add(new SqlParameter("@ID", id));

            return await command.ExecuteNonQueryAsync();
        }

        public async Task<string> ExecuteAsync(int id)
        {
            // This is a placeholder - actual execution logic would go here
            return $"Agent {id} executed successfully.";
        }
    }
}