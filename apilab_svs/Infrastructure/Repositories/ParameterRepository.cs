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
    public class ParameterRepository : IParameterRepository
    {
        private readonly AppDbContext _context;

        public ParameterRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Parameter>> GetAllAsync()
        {
            var query = "SELECT Id, parameter_group_id as ParameterGroupId, name as Name, type as Type, is_required as IsRequired, is_root_parameter as IsRootParameter, root_parameter_id as RootParameterId FROM Parameters";
            var parameters = new List<Parameter>();

            using var connection = _context.CreateConnection();
            connection.Open();
            using var command = connection.CreateCommand();
            command.CommandText = query;

            using var reader = await ((SqlCommand)command).ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                parameters.Add(MapToEntity(reader));
            }

            return parameters;
        }

        public async Task<IEnumerable<Parameter>> GetByGroupIdAsync(int parameterGroupId)
        {
            var query = "SELECT Id, parameter_group_id as ParameterGroupId, name as Name, type as Type, is_required as IsRequired, is_root_parameter as IsRootParameter, root_parameter_id as RootParameterId FROM Parameters WHERE parameter_group_id = @ParameterGroupId";
            var parameters = new List<Parameter>();

            using var connection = _context.CreateConnection();
            connection.Open();
            using var command = connection.CreateCommand();
            command.CommandText = query;
            
            AddParameter(command, "@ParameterGroupId", parameterGroupId);

            using var reader = await ((SqlCommand)command).ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                parameters.Add(MapToEntity(reader));
            }

            return parameters;
        }

        public async Task<Parameter?> GetAsync(int parameterGroupId, string name)
        {
            var query = "SELECT Id, parameter_group_id as ParameterGroupId, name as Name, type as Type, is_required as IsRequired, is_root_parameter as IsRootParameter, root_parameter_id as RootParameterId FROM Parameters WHERE parameter_group_id = @ParameterGroupId AND name = @Name";

            using var connection = _context.CreateConnection();
            connection.Open();
            using var command = connection.CreateCommand();
            command.CommandText = query;
            
            AddParameter(command, "@ParameterGroupId", parameterGroupId);
            AddParameter(command, "@Name", name);

            using var reader = await ((SqlCommand)command).ExecuteReaderAsync();
            if (await reader.ReadAsync())
            {
                return MapToEntity(reader);
            }

            return null;
        }

        public async Task<int> AddAsync(Parameter p)
        {
            var query = "INSERT INTO Parameters (parameter_group_id, name, type, is_required, is_root_parameter, root_parameter_id) OUTPUT INSERTED.Id VALUES (@ParameterGroupId, @Name, @Type, @IsRequired, @IsRootParameter, @RootParameterId)";
            
            using var connection = _context.CreateConnection();
            connection.Open();
            using var command = connection.CreateCommand();
            command.CommandText = query;

            AddParameter(command, "@ParameterGroupId", p.ParameterGroupId);
            AddParameter(command, "@Name", p.Name);
            AddParameter(command, "@Type", p.Type);
            AddParameter(command, "@IsRequired", p.IsRequired);
            AddParameter(command, "@IsRootParameter", p.IsRootParameter);
            AddParameter(command, "@RootParameterId", (object?)p.RootParameterId ?? DBNull.Value);

            var result = await ((SqlCommand)command).ExecuteScalarAsync();
            return result != null ? (int)result : 0;
        }

        public async Task<bool> UpdateAsync(Parameter p)
        {
            var query = "UPDATE Parameters SET type = @Type, is_required = @IsRequired, is_root_parameter = @IsRootParameter, root_parameter_id = @RootParameterId WHERE parameter_group_id = @ParameterGroupId AND name = @Name";
            
            using var connection = _context.CreateConnection();
            connection.Open();
            using var command = connection.CreateCommand();
            command.CommandText = query;

            AddParameter(command, "@ParameterGroupId", p.ParameterGroupId);
            AddParameter(command, "@Name", p.Name);
            AddParameter(command, "@Type", p.Type);
            AddParameter(command, "@IsRequired", p.IsRequired);
            AddParameter(command, "@IsRootParameter", p.IsRootParameter);
            AddParameter(command, "@RootParameterId", (object?)p.RootParameterId ?? DBNull.Value);

            var rowsAffected = await ((SqlCommand)command).ExecuteNonQueryAsync();
            return rowsAffected > 0;
        }

        public async Task<bool> DeleteAsync(int parameterGroupId, string name)
        {
            var query = "DELETE FROM Parameters WHERE parameter_group_id = @ParameterGroupId AND name = @Name";
            
            using var connection = _context.CreateConnection();
            connection.Open();
            using var command = connection.CreateCommand();
            command.CommandText = query;

            AddParameter(command, "@ParameterGroupId", parameterGroupId);
            AddParameter(command, "@Name", name);

            var rowsAffected = await ((SqlCommand)command).ExecuteNonQueryAsync();
            return rowsAffected > 0;
        }

        public async Task<bool> DeleteByGroupIdAsync(int parameterGroupId)
        {
            var query = @"
                WHILE EXISTS(SELECT 1 FROM Parameters WHERE parameter_group_id = @ParameterGroupId)
                BEGIN
                    -- Delete leaf parameters first
                    DELETE FROM Parameters 
                    WHERE parameter_group_id = @ParameterGroupId 
                      AND Id NOT IN (SELECT ISNULL(root_parameter_id, -1) FROM Parameters WHERE parameter_group_id = @ParameterGroupId)
                END
            ";
            
            using var connection = _context.CreateConnection();
            connection.Open();
            using var command = connection.CreateCommand();
            command.CommandText = query;

            AddParameter(command, "@ParameterGroupId", parameterGroupId);

            var rowsAffected = await ((SqlCommand)command).ExecuteNonQueryAsync();
            return rowsAffected > 0;
        }

        private void AddParameter(IDbCommand command, string paramName, object value)
        {
            var param = command.CreateParameter();
            param.ParameterName = paramName;
            param.Value = value;
            command.Parameters.Add(param);
        }

        private Parameter MapToEntity(IDataReader reader)
        {
            return new Parameter
            {
                Id = reader.GetInt32(reader.GetOrdinal("Id")),
                ParameterGroupId = reader.GetInt32(reader.GetOrdinal("ParameterGroupId")),
                Name = reader.IsDBNull(reader.GetOrdinal("Name")) ? string.Empty : reader.GetString(reader.GetOrdinal("Name")),
                Type = reader.IsDBNull(reader.GetOrdinal("Type")) ? string.Empty : reader.GetString(reader.GetOrdinal("Type")),
                IsRequired = reader.GetBoolean(reader.GetOrdinal("IsRequired")),
                IsRootParameter = reader.GetBoolean(reader.GetOrdinal("IsRootParameter")),
                RootParameterId = reader.IsDBNull(reader.GetOrdinal("RootParameterId")) ? null : reader.GetInt32(reader.GetOrdinal("RootParameterId"))
            };
        }
    }
}
