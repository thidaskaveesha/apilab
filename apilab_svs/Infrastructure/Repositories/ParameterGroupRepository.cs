using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using apilab_svs.Domain.Interfaces;
using apilab_svs.Infrastructure.Data;

namespace apilab_svs.Infrastructure.Repositories
{
    public class ParameterGroupRepository : IParameterGroupRepository
    {
        private readonly AppDbContext _context;

        public ParameterGroupRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<int> CreateAsync()
        {
            var query = "INSERT INTO ParameterGroups DEFAULT VALUES; SELECT SCOPE_IDENTITY();";
            
            using var connection = _context.CreateConnection();
            connection.Open();
            using var command = connection.CreateCommand();
            command.CommandText = query;

            var result = await ((SqlCommand)command).ExecuteScalarAsync();
            return result != null ? System.Convert.ToInt32(result) : 0;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var query = "DELETE FROM ParameterGroups WHERE id = @Id";
            
            using var connection = _context.CreateConnection();
            connection.Open();
            using var command = connection.CreateCommand();
            command.CommandText = query;

            var param = command.CreateParameter();
            param.ParameterName = "@Id";
            param.Value = id;
            command.Parameters.Add(param);

            var rowsAffected = await ((SqlCommand)command).ExecuteNonQueryAsync();
            return rowsAffected > 0;
        }
    }
}
