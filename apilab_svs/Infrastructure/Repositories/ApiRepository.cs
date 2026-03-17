using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using apilab_svs.Domain.Entities;
using apilab_svs.Domain.Interfaces;
using apilab_svs.Infrastructure.Data;

namespace apilab_svs.Infrastructure.Repositories
{
    public class ApiRepository : IApiRepository
    {
        private readonly AppDbContext _context;

        public ApiRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Api>> GetAllAsync()
        {
            var query = "SELECT id as Id, title as Title, resource as Resource, method as Method, apikey as ApiKey, parameter_group_id as ParameterGroupId FROM APIs";
            var apis = new List<Api>();

            using var connection = _context.CreateConnection();
            connection.Open();
            using var command = connection.CreateCommand();
            command.CommandText = query;

            using var reader = await ((SqlCommand)command).ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                apis.Add(new Api
                {
                    Id = reader.GetInt32(reader.GetOrdinal("Id")),
                    Title = reader.IsDBNull(reader.GetOrdinal("Title")) ? string.Empty : reader.GetString(reader.GetOrdinal("Title")),
                    Resource = reader.IsDBNull(reader.GetOrdinal("Resource")) ? string.Empty : reader.GetString(reader.GetOrdinal("Resource")),
                    Method = reader.IsDBNull(reader.GetOrdinal("Method")) ? string.Empty : reader.GetString(reader.GetOrdinal("Method")),
                    ApiKey = reader.IsDBNull(reader.GetOrdinal("ApiKey")) ? null : reader.GetString(reader.GetOrdinal("ApiKey")),
                    ParameterGroupId = reader.IsDBNull(reader.GetOrdinal("ParameterGroupId")) ? null : reader.GetInt32(reader.GetOrdinal("ParameterGroupId"))
                });
            }

            return apis;
        }

        public async Task<Api?> GetByIdAsync(int id)
        {
            var query = "SELECT id as Id, title as Title, resource as Resource, method as Method, apikey as ApiKey, parameter_group_id as ParameterGroupId FROM APIs WHERE id = @Id";
            
            using var connection = _context.CreateConnection();
            connection.Open();
            using var command = connection.CreateCommand();
            command.CommandText = query;
            
            AddParameter(command, "@Id", id);

            using var reader = await ((SqlCommand)command).ExecuteReaderAsync();
            if (await reader.ReadAsync())
            {
                return new Api
                {
                    Id = reader.GetInt32(reader.GetOrdinal("Id")),
                    Title = reader.IsDBNull(reader.GetOrdinal("Title")) ? string.Empty : reader.GetString(reader.GetOrdinal("Title")),
                    Resource = reader.IsDBNull(reader.GetOrdinal("Resource")) ? string.Empty : reader.GetString(reader.GetOrdinal("Resource")),
                    Method = reader.IsDBNull(reader.GetOrdinal("Method")) ? string.Empty : reader.GetString(reader.GetOrdinal("Method")),
                    ApiKey = reader.IsDBNull(reader.GetOrdinal("ApiKey")) ? null : reader.GetString(reader.GetOrdinal("ApiKey")),
                    ParameterGroupId = reader.IsDBNull(reader.GetOrdinal("ParameterGroupId")) ? null : reader.GetInt32(reader.GetOrdinal("ParameterGroupId"))
                };
            }

            return null;
        }

        public async Task<int> AddAsync(Api api)
        {
            var query = "INSERT INTO APIs (title, resource, method, apikey, parameter_group_id) OUTPUT INSERTED.id VALUES (@Title, @Resource, @Method, @ApiKey, @ParameterGroupId)";
            
            using var connection = _context.CreateConnection();
            connection.Open();
            using var command = connection.CreateCommand();
            command.CommandText = query;

            AddParameter(command, "@Title", api.Title);
            AddParameter(command, "@Resource", api.Resource);
            AddParameter(command, "@Method", api.Method);
            AddParameter(command, "@ApiKey", (object?)api.ApiKey ?? DBNull.Value);
            AddParameter(command, "@ParameterGroupId", (object?)api.ParameterGroupId ?? DBNull.Value);

            var result = await ((SqlCommand)command).ExecuteScalarAsync();
            return result != null ? (int)result : 0;
        }

        public async Task<bool> UpdateAsync(Api api)
        {
            var query = "UPDATE APIs SET title = @Title, resource = @Resource, method = @Method, apikey = @ApiKey, parameter_group_id = @ParameterGroupId WHERE id = @Id";
            
            using var connection = _context.CreateConnection();
            connection.Open();
            using var command = connection.CreateCommand();
            command.CommandText = query;

            AddParameter(command, "@Id", api.Id);
            AddParameter(command, "@Title", api.Title);
            AddParameter(command, "@Resource", api.Resource);
            AddParameter(command, "@Method", api.Method);
            AddParameter(command, "@ApiKey", (object?)api.ApiKey ?? DBNull.Value);
            AddParameter(command, "@ParameterGroupId", (object?)api.ParameterGroupId ?? DBNull.Value);

            var rowsAffected = await ((SqlCommand)command).ExecuteNonQueryAsync();
            return rowsAffected > 0;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var query = "DELETE FROM APIs WHERE id = @Id";
            
            using var connection = _context.CreateConnection();
            connection.Open();
            using var command = connection.CreateCommand();
            command.CommandText = query;

            AddParameter(command, "@Id", id);

            var rowsAffected = await ((SqlCommand)command).ExecuteNonQueryAsync();
            return rowsAffected > 0;
        }

        private void AddParameter(IDbCommand command, string name, object value)
        {
            var param = command.CreateParameter();
            param.ParameterName = name;
            param.Value = value;
            command.Parameters.Add(param);
        }
    }
}
